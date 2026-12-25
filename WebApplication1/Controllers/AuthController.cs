using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Model;
using ViewModel;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/auth")]
[RequestSizeLimit(8192)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AuthController : ControllerBase
{
    private readonly AccountDB db;
    private readonly PasswordReset reset;
    private static readonly string Dummy = PasswordStorage.Hash("", Guid.NewGuid().ToString());

    public AuthController(AccountDB db, PasswordReset reset)
    {
        this.db = db;
        this.reset = reset;
    }

    [HttpPost("register")]
    [EnableRateLimiting("accounts")]
    public IActionResult Register(RegisterRequest request)
    {
        string error = request.Validate();
        if (error.Length > 0) return BadRequest(new AccountResult(error));
        string hash = PasswordStorage.Hash(request.Email, request.Password);
        // גם בכתובת כפולה מתקבלת אותה הודעה, בלי ליצור רשומה נוספת.
        db.Register(request.Name, request.Email, hash);
        return Ok(new AccountResult("אם הכתובת חדשה, החשבון נוצר. אפשר להתחבר", success: true));
    }

    [HttpPost("login")]
    [EnableRateLimiting("accounts")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        string error = request.Validate();
        if (error.Length > 0) return BadRequest(new AccountResult(error));
        AccountResult denied = new AccountResult("פרטי ההתחברות שגויים או שהחשבון אינו פעיל");
        StoredAccount? found = db.Find(request.Email);
        if (found == null)
        {
            // גם בכתובת לא קיימת מבצעים בדיקת גיבוב.
            PasswordStorage.Verify(request.Email, Dummy, request.Password);
            return Unauthorized(denied);
        }
        Account user = found.User;
        string stored = found.Password;
        if (stored.StartsWith(PasswordStorage.Prefix, StringComparison.Ordinal))
        {
            if (!PasswordStorage.Verify(request.Email, stored, request.Password))
                return Unauthorized(denied);
        }
        else
        {
            // שדרוג שקט של סיסמה ישנה רק אחרי אימות מוצלח.
            string hash = PasswordStorage.Hash(request.Email, request.Password);
            if (stored != request.Password || !db.UpgradePassword(user.Id, stored, hash, user.Email))
                return Unauthorized(denied);
            stored = hash;
        }

        ClaimsIdentity identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
        identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
        identity.AddClaim(new Claim(ClaimTypes.Name, user.Name));
        identity.AddClaim(new Claim(ClaimTypes.Email, user.Email));
        identity.AddClaim(new Claim(ClaimTypes.Role, user.Role));
        identity.AddClaim(new Claim("password-version", reset.Stamp(stored)));
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return Ok(new AccountResult("התחברת בהצלחה", user, true));
    }

    [HttpPost("forgot")]
    [EnableRateLimiting("reset")]
    public IActionResult Forgot(EmailRequest request)
    {
        string error = request.Validate();
        if (error.Length > 0) return BadRequest(new AccountResult(error));
        if (!reset.Request(request.Email))
            return StatusCode(503, new AccountResult("שירות הדוא״ל אינו זמין כרגע. יש לבדוק את הגדרות השרת"));
        return Ok(new AccountResult("אם קיים חשבון פעיל בכתובת זו, יישלח קוד לעשר דקות", success: true));
    }

    [HttpPost("verify")]
    [EnableRateLimiting("reset")]
    public IActionResult VerifyCode(VerifyRequest request)
    {
        string error = request.Validate();
        if (error.Length > 0) return BadRequest(new AccountResult(error));
        AccountResult result = reset.Verify(request.Email, request.Code);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }

    [HttpPost("reset")]
    [EnableRateLimiting("reset")]
    public async Task<IActionResult> ResetPassword(ResetRequest request)
    {
        string error = request.Validate();
        if (error.Length > 0) return BadRequest(new AccountResult(error));
        AccountResult result = reset.Finish(request);
        if (!result.Success) return BadRequest(result);
        await HttpContext.SignOutAsync();
        return Ok(result);
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        // הפרטים מגיעים מהכניסה שאומתה בשרת.
        string? number = User.FindFirstValue(ClaimTypes.NameIdentifier);
        string? name = User.FindFirstValue(ClaimTypes.Name);
        string? email = User.FindFirstValue(ClaimTypes.Email);
        string? role = User.FindFirstValue(ClaimTypes.Role);
        int id;
        if (!int.TryParse(number, out id)) return Unauthorized();
        if (name == null || email == null || role == null) return Unauthorized();
        return Ok(new Account(id, name, email, role));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return Ok(new AccountResult("התנתקת בהצלחה", success: true));
    }
}
