using Microsoft.AspNetCore.Identity;

namespace ViewModel;

// הספרייה של Microsoft מייצרת מלח אקראי ומבצעת את פעולת הגיבוב.
// הקידומת מבדילה בין נתונים חדשים לבין חשבונות מהגרסה הישנה.
public static class PasswordStorage
{
    public const string Prefix = "identity:";
    private static readonly PasswordHasher<string> Hasher = new PasswordHasher<string>();

    public static string Hash(string email, string password)
    {
        return Prefix + Hasher.HashPassword(email, password);
    }

    public static bool Verify(string email, string stored, string password)
    {
        if (!stored.StartsWith(Prefix, StringComparison.Ordinal)) return false;
        string encoded = stored.Substring(Prefix.Length);
        try
        {
            PasswordVerificationResult result = Hasher.VerifyHashedPassword(email, encoded, password);
            return result != PasswordVerificationResult.Failed;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
