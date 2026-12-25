namespace Model;

public class PasswordCheck
{
    public bool LengthOK { get; private set; }
    public bool HardToGuess { get; private set; }
    public bool NotPersonal { get; private set; }
    public bool Match { get; private set; }
    public int Strength { get; private set; }
    public string Error { get; private set; } = "";

    public PasswordCheck(string password, string confirmation, string name, string email)
    {
        if (password == null) password = "";
        if (name == null) name = "";
        if (email == null) email = "";
        email = email.Trim().ToLowerInvariant();
        string user = email;
        int at = email.IndexOf('@');
        if (at > 0) user = email.Substring(0, at);

        // רק לצורך השוואה. לא משנים את הרווחים בסיסמה שנשמרת.
        string text = password.Trim().ToLowerInvariant();
        int length = 0;
        for (int i = 0; i < password.Length; i++)
        {
            // אימוג׳י יכול לתפוס שני תאים במחרוזת אך נחשב תו אחד.
            if (!char.IsLowSurrogate(password[i])) length++;
        }
        LengthOK = length >= 15 && password.Length <= 128;
        NotPersonal = text != name.Trim().ToLowerInvariant() && text != email && text != user;
        Match = password.Length > 0 && password == confirmation;
        HardToGuess = password.Length <= 128 && !IsEasy(text);

        if (text.Length == 0) Error = "יש להזין סיסמה";
        else if (!LengthOK) Error = "נדרשים לפחות 15 תווים ועד 128 תווים";
        else if (!NotPersonal) Error = "הסיסמה צריכה להיות שונה מהשם ומהדוא״ל";
        else if (!HardToGuess) Error = "הסיסמה נפוצה או צפויה מדי. נסו ביטוי ארוך וייחודי";
        else if (!Match) Error = "הסיסמאות אינן תואמות";
        Strength = CheckPasswordStrength(password, length);
    }

    private bool IsEasy(string text)
    {
        string compact = text.Replace(" ", "").Replace("\t", "");
        if (text.Length < 8 || compact.Length == 0) return true;
        string[] common = { "password", "passw0rd", "p@ssword", "p@ssw0rd", "qwerty", "admin",
            "letmein", "iloveyou", "welcome", "סיסמה", "סיסמא", "cardealership",
            "correcthorsebatterystaple", "thisismypassword", "changeme", "123456789", "abc123", "qwertyuiop", "administrator", "passwordpassword", "letmeinplease", "football", "iloveyouforever", "passwordqwerty", "monkey", "abcdefgh" };
        for (int i = 0; i < common.Length; i++)
        {
            if (compact == common[i]) return true;
            if (compact.StartsWith(common[i], StringComparison.Ordinal))
            {
                bool hasOtherLetters = false;
                for (int j = common[i].Length; j < compact.Length; j++)
                {
                    if (char.IsLetter(compact[j])) hasOtherLetters = true;
                }
                if (!hasOtherLetters) return true;
            }
        }

        string[] sequences = { "012345678901234567890123456789", "987654321098765432109876543210",
            "abcdefghijklmnopqrstuvwxyz", "zyxwvutsrqponmlkjihgfedcba", "qwertyuiopasdfghjklzxcvbnm",
            "אבגדהוזחטיכלמנסעפצקרשת", "abcdefghijklmnopqrstuvwxyz0123456789" };
        for (int i = 0; i < sequences.Length; i++)
        {
            if (sequences[i].Contains(compact)) return true;
        }

        // מזהים חזרה על אותה מילה או אותה סדרת תווים.
        for (int size = 1; size <= compact.Length / 2; size++)
        {
            bool repeated = true;
            for (int i = size; i < compact.Length; i++)
            {
                if (compact[i] != compact[i % size])
                {
                    repeated = false;
                    break;
                }
            }
            if (repeated) return true;
        }
        int different = 0;
        for (int i = 0; i < compact.Length; i++)
        {
            if (compact.IndexOf(compact[i]) == i) different++;
        }
        return different < 4;
    }

    private int CheckPasswordStrength(string password, int length)
    {
        // הערכה בלבד. אין חובה לכלול ספרה, סימן או אות גדולה.
        if (!LengthOK || !HardToGuess || !NotPersonal) return 1;
        bool upper = false, lower = false, number = false, other = false;
        for (int i = 0; i < password.Length; i++)
        {
            char c = password[i];
            if (char.IsUpper(c)) upper = true;
            else if (char.IsLetter(c)) lower = true;
            else if (char.IsDigit(c)) number = true;
            else other = true;
        }
        int groups = 0;
        if (upper) groups++;
        if (lower) groups++;
        if (number) groups++;
        if (other) groups++;
        if (length >= 22 || (length >= 18 && groups >= 3)) return 3;
        return 2;
    }
}
