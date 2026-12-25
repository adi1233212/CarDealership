using WebApplication1;
using Microsoft.AspNetCore.Authentication;
using System.Threading.RateLimiting;
using System.Data.OleDb;
using System.Security.Claims;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.RateLimiting;
using Model;
using ViewModel;

[assembly: System.Runtime.Versioning.SupportedOSPlatform("windows")]

public class Program
{
    public static void Main(string[] args)
    {
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("The Access database requires Windows and Microsoft ACE.");

        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        string database = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
            "../../../../ViewModel/CarDealershipDataBase.accdb"));
        OleDbConnectionStringBuilder connection = new OleDbConnectionStringBuilder
        {
            Provider = "Microsoft.ACE.OLEDB.12.0",
            DataSource = database
        };
        builder.Services.AddSingleton(new AccountDB(connection.ConnectionString));

        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<IResetMail, ResetMail>();
        builder.Services.AddSingleton<PasswordReset>();
        // משתמשים באותו עצם גם לבקשות האיפוס וגם למשלוח הדואר ברקע.
        builder.Services.AddHostedService<PasswordReset>(GetResetService);
        builder.Services.AddControllers().AddJsonOptions(ConfigureJson);
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(ConfigureCookie);
        builder.Services.AddAuthorization();
        builder.Services.AddRateLimiter(ConfigureLimits);
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        WebApplication app = builder.Build();
        app.UseExceptionHandler(ConfigureError);
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        app.Use(RequireHttps);
        app.UseRouting();
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();

    }

    private static PasswordReset GetResetService(IServiceProvider provider)
    {
        return provider.GetRequiredService<PasswordReset>();
    }

    // השרת יכול לקבל סיסמה אבל אסור לו לשלוח אותה בחזרה, גם בתוך רשימת מכירות.
    private static void ConfigureJson(Microsoft.AspNetCore.Mvc.JsonOptions options)
    {
        DefaultJsonTypeInfoResolver resolver = new DefaultJsonTypeInfoResolver();
        resolver.Modifiers.Add(HidePassword);
        options.JsonSerializerOptions.TypeInfoResolver = resolver;
    }

    private static void HidePassword(JsonTypeInfo type)
    {
        if (type.Type == typeof(Users))
        {
            for (int i = 0; i < type.Properties.Count; i++)
            {
                if (type.Properties[i].Name.Equals("Pass", StringComparison.OrdinalIgnoreCase))
                    type.Properties[i].ShouldSerialize = SkipPassword;
            }
        }
    }

    private static bool SkipPassword(object user, object? value)
    {
        return false;
    }

    private static void ConfigureCookie(CookieAuthenticationOptions options)
    {
        options.Cookie.Name = "CarDealership.Session";
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.Events.OnValidatePrincipal = CheckSession;
        options.Events.OnRedirectToLogin = LoginRequired;
        options.Events.OnRedirectToAccessDenied = AccessDenied;
    }

    // בודקים שוב את התפקיד ואת גרסת הסיסמה כדי לבטל כניסה ישנה אחרי שינוי.
    private static Task CheckSession(CookieValidatePrincipalContext context)
    {
        ClaimsPrincipal? principal = context.Principal;
        if (principal == null)
        {
            context.RejectPrincipal();
            return Task.CompletedTask;
        }
        string? email = principal.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrWhiteSpace(email))
        {
            context.RejectPrincipal();
            return Task.CompletedTask;
        }
        AccountDB db = context.HttpContext.RequestServices.GetRequiredService<AccountDB>();
        PasswordReset reset = context.HttpContext.RequestServices.GetRequiredService<PasswordReset>();
        StoredAccount? found = db.Find(email.Trim().ToLowerInvariant());
        if (found == null || reset.Stamp(found.Password) != principal.FindFirstValue("password-version")
            || found.User.Id.ToString() != principal.FindFirstValue(ClaimTypes.NameIdentifier)
            || found.User.Role != principal.FindFirstValue(ClaimTypes.Role))
            context.RejectPrincipal();
        return Task.CompletedTask;
    }

    private static Task LoginRequired(RedirectContext<CookieAuthenticationOptions> context)
    {
        context.Response.StatusCode = 401;
        return Task.CompletedTask;
    }

    private static Task AccessDenied(RedirectContext<CookieAuthenticationOptions> context)
    {
        context.Response.StatusCode = 403;
        return Task.CompletedTask;
    }

    // שומרים על שתי מכסות נפרדות של בקשות בדקה.
    private static void ConfigureLimits(RateLimiterOptions options)
    {
        options.RejectionStatusCode = 429;
        options.AddFixedWindowLimiter("reset", ResetLimit);
        options.AddFixedWindowLimiter("accounts", AccountLimit);
    }

    private static void ResetLimit(FixedWindowRateLimiterOptions limit)
    {
        limit.PermitLimit = 60;
        limit.Window = TimeSpan.FromMinutes(1);
    }

    private static void AccountLimit(FixedWindowRateLimiterOptions limit)
    {
        limit.PermitLimit = 30;
        limit.Window = TimeSpan.FromMinutes(1);
    }

    private static void ConfigureError(IApplicationBuilder handler)
    {
        handler.Run(ShowError);
    }

    private static async Task ShowError(HttpContext context)
    {
        context.Response.StatusCode = 500;
        await context.Response.WriteAsJsonAsync(new AccountResult("שגיאת שרת. יש לבדוק את החיבור למסד הנתונים"));
    }

    // לא מעבירים סיסמאות בחיבור שאינו מוצפן.
    private static async Task RequireHttps(HttpContext context, RequestDelegate next)
    {
        PathString path = context.Request.Path;
        if (!context.Request.IsHttps && (path.StartsWithSegments("/api/auth") ||
            path.StartsWithSegments("/api/ApiInsert/InsertUsers") ||
            path.StartsWithSegments("/api/ApiUpdate/UpdateUsers")))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
        }
        else
        {
            await next(context);
        }
    }
}
