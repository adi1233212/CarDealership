using System.Net.Mail;

namespace Model;

// גם לקוח WPF וגם השרת משתמשים באותן בדיקות. השרת לא סומך על הלקוח.
public class EmailRequest
{
    public string Email { get; set; } = "";

    // אם הנתונים תקינים מחזירים מחרוזת ריקה. אחרת מחזירים הודעת שגיאה.
    public virtual string Validate()
    {
        if (string.IsNullOrWhiteSpace(Email)) return "יש להזין כתובת דוא״ל";
        Email = Email.Trim().ToLowerInvariant();
        string error = "כתובת הדוא״ל אינה תקינה";
        if (Email.Length > 254) return error;
        for (int i = 0; i < Email.Length; i++)
        {
            if (char.IsWhiteSpace(Email[i]) || char.IsControl(Email[i])) return error;
        }
        if (!MailAddress.TryCreate(Email, out MailAddress? address)) return error;
        if (address.Address != Email || !address.Host.Contains('.') || address.Host.EndsWith('.'))
            return error;
        if (Uri.CheckHostName(address.Host) != UriHostNameType.Dns) return error;
        if (address.User.Contains("..") || address.User.StartsWith('.') || address.User.EndsWith('.'))
            return error;
        return "";
    }
}

public class LoginRequest : EmailRequest
{
    public string Password { get; set; } = "";

    public override string Validate()
    {
        string error = base.Validate();
        if (error.Length > 0) return error;
        // לא חוסמים משתמש ותיק רק כי הסיסמה הישנה קצרה.
        if (string.IsNullOrWhiteSpace(Password)) return "יש להזין סיסמה";
        if (Password.Length > 128) return "הסיסמה יכולה להכיל עד 128 תווים";
        return "";
    }
}

public class RegisterRequest : LoginRequest
{
    public string Name { get; set; } = "";
    public string ConfirmPassword { get; set; } = "";

    public override string Validate()
    {
        if (string.IsNullOrWhiteSpace(Name)) return "יש להזין שם מלא";
        Name = Name.Trim();
        string message = "יש להזין שם באורך 2–80 תווים ללא מספרים";
        if (Name.Length > 80 || !char.IsLetter(Name[0])) return message;
        int letters = 0;
        for (int i = 0; i < Name.Length; i++)
        {
            char c = Name[i];
            if (char.IsLetter(c)) letters++;
            else if (!" '’׳״-".Contains(c) &&
                     char.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                return message;
        }
        if (letters < 2) return message;
        string error = base.Validate();
        if (error.Length > 0) return error;
        PasswordCheck check = new PasswordCheck(Password, ConfirmPassword, Name, Email);
        return check.Error;
    }
}

public class VerifyRequest : EmailRequest
{
    public string Code { get; set; } = "";
}

public class ResetRequest : LoginRequest
{
    public string Token { get; set; } = "";
    public string ConfirmPassword { get; set; } = "";
}

// אלה הפרטים שמותר להחזיר למסך לאחר התחברות.
public class Account
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }

    public Account(int id, string name, string email, string role)
    {
        Id = id;
        Name = name;
        Email = email;
        Role = role;
    }
}

public class AccountResult
{
    public string Message { get; set; }
    public Account? User { get; set; }
    public bool Success { get; set; }

    public AccountResult(string message, Account? user = null, bool success = false)
    {
        Message = message;
        User = user;
        Success = success;
    }

    // מוחזרים רק למי שכבר הוכיח גישה למייל.
    public string? ResetToken { get; set; }
    public string? VerifiedName { get; set; }
}
