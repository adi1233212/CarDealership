using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Model;
using ViewModel;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/auth")]
[RequestSizeLimit(8192)]
public class AuthController(AccountDB db) : ControllerBase
{
    private const string Prefix = "identity:";
    private static readonly PasswordHasher<string> Hasher = new();
    internal static string Hash(string email, string password) =>
        Prefix + Hasher.HashPassword(email, password);

    [HttpPost("register")]
    [EnableRateLimiting("accounts")]
    public IActionResult Register(RegisterRequest request)
    {
        string? error = request.Validate();
        if (error != null) return BadRequest(new AccountResult(error));
        if (!db.Register(request.Name, request.Email, Hash(request.Email, request.Password)))
            return Conflict(new AccountResult("כתובת הדוא״ל כבר רשומה במערכת"));
        return Ok(new AccountResult("החשבון נוצר בהצלחה. אפשר להתחבר כעת", Success: true));
    }

    [HttpPost("login")]
    [EnableRateLimiting("accounts")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        string? error = request.Validate();
        if (error != null) return BadRequest(new AccountResult(error));
        var denied = new AccountResult("פרטי ההתחברות שגויים או שהחשבון אינו פעיל");
        var found = db.Find(request.Email);
        if (found == null) return Unauthorized(denied);
        var (user, stored) = found.Value;
        if (stored.StartsWith(Prefix, StringComparison.Ordinal))
        {
            var result = Hasher.VerifyHashedPassword(request.Email, stored[Prefix.Length..], request.Password);
            if (result == PasswordVerificationResult.Failed) return Unauthorized(denied);
        }
        else
        {
            // The original Access file stores plain passwords. Upgrade only after a match.
            if (stored != request.Password ||
                !db.UpgradePassword(user.Id, stored, Hash(request.Email, request.Password)))
                return Unauthorized(denied);
        }

        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        }, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return Ok(new AccountResult("התחברת בהצלחה", user, true));
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me() => Ok(new Account(
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
        User.Identity!.Name!, User.FindFirstValue(ClaimTypes.Email)!, User.FindFirstValue(ClaimTypes.Role)!));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return Ok(new AccountResult("התנתקת בהצלחה", Success: true));
    }
}

