using System.Data.OleDb;
using System.Security.Claims;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.RateLimiting;
using Model;
using ViewModel;

[assembly: System.Runtime.Versioning.SupportedOSPlatform("windows")]

if (!OperatingSystem.IsWindows())
    throw new PlatformNotSupportedException("The Access database requires Windows and Microsoft ACE.");

var builder = WebApplication.CreateBuilder(args);
var database = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
    "../../../../ViewModel/CarDealershipDataBase.accdb"));
var connection = new OleDbConnectionStringBuilder
{
    Provider = "Microsoft.ACE.OLEDB.12.0",
    DataSource = database
};
builder.Services.AddSingleton(new AccountDB(connection.ConnectionString));

// Never return the password field, including users nested in sales or favorites.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    var resolver = new DefaultJsonTypeInfoResolver();
    resolver.Modifiers.Add(type =>
    {
        if (type.Type == typeof(Users))
            type.Properties.Single(p => p.Name == "pass").ShouldSerialize = (_, _) => false;
    });
    options.JsonSerializerOptions.TypeInfoResolver = resolver;
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "CarDealership.Session";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.Events.OnValidatePrincipal = context =>
        {
            var principal = context.Principal!;
            var db = context.HttpContext.RequestServices.GetRequiredService<AccountDB>();
            var found = db.Find(principal.FindFirstValue(ClaimTypes.Email)!.Trim().ToLowerInvariant());
            if (found == null || found.Value.User.Id.ToString() != principal.FindFirstValue(ClaimTypes.NameIdentifier)
                || found.Value.User.Role != principal.FindFirstValue(ClaimTypes.Role))
                context.RejectPrincipal();
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = 401;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = 403;
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.AddFixedWindowLimiter("accounts", limit =>
    {
        limit.PermitLimit = 30;
        limit.Window = TimeSpan.FromMinutes(1);
    });
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseExceptionHandler(handler => handler.Run(async context =>
{
    context.Response.StatusCode = 500;
    await context.Response.WriteAsJsonAsync(new AccountResult("שגיאת שרת. יש לבדוק את החיבור למסד הנתונים"));
}));
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();


