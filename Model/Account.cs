using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Model;

public class LoginRequest
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";

    public virtual string? Validate()
    {
        Email = Email?.Trim().ToLowerInvariant() ?? "";
        if (Email.Length == 0) return "יש להזין כתובת דוא״ל";
        if (Email.Length > 254 || Email.Any(char.IsWhiteSpace) ||
            !MailAddress.TryCreate(Email, out var address) || address.Address != Email ||
            !address.Host.Contains('.') || Uri.CheckHostName(address.Host) != UriHostNameType.Dns ||
            address.Host.EndsWith('.') || address.User.Contains("..") || address.User.StartsWith('.') ||
            address.User.EndsWith('.'))
            return "כתובת הדוא״ל אינה תקינה";
        if (string.IsNullOrWhiteSpace(Password)) return "יש להזין סיסמה";
        if (Password.Length > 128) return "הסיסמה יכולה להכיל עד 128 תווים";
        return null;
    }
}

public class RegisterRequest : LoginRequest
{
    public string Name { get; set; } = "";
    public string ConfirmPassword { get; set; } = "";

    public override string? Validate()
    {
        Name = Name?.Trim() ?? "";
        if (Name.Length > 80 || Name.Count(char.IsLetter) < 2 ||
            !Regex.IsMatch(Name, @"^\p{L}[\p{L}\p{M} '’׳״-]*$"))
            return "יש להזין שם באורך 2–80 תווים ללא מספרים";
        string? error = base.Validate();
        if (error != null) return error;
        if (Password.Length < 8 || !Password.Any(char.IsLetter) || !Password.Any(char.IsDigit))
            return "נדרשים לפחות 8 תווים, כולל אות וספרה";
        if (Password != ConfirmPassword) return "הסיסמאות אינן תואמות";
        return null;
    }
}

public record Account(int Id, string Name, string Email, string Role);
public record AccountResult(string Message, Account? User = null, bool Success = false);

