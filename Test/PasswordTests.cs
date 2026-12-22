using Model;

namespace Test;

public static class PasswordTests
{
    private static void Check(string title, string value, bool expected)
    {
        PasswordCheck check = new PasswordCheck(value, value, "Alexander Peterson", "alex@example.org");
        bool actual = check.Error == null;
        if (actual != expected) throw new Exception(title);
        Console.WriteLine("PASS " + title);
    }

    public static void Run()
    {
        Check("empty", "", false);
        Check("spaces only", new string(' ', 20), false);
        Check("14 characters", "Cloudsandsea82", false);
        Check("15 characters", "Cloudsandsea821", true);
        Check("common", "Password123456789!", false);
        Check("repeated", "abcdefabcdefabcdef", false);
        Check("sequence", "12345678901234567890", false);
        Check("digits", "51740286173948652", true);
        Check("letters", "Tigersacrosstheharbor", true);
        Check("symbols", "&*#@%!-+=~^/_?<>", true);
        Check("long phrase", "שדות ירוקים ליד בית הספר!", true);
        Check("same name", "Alexander Peterson", false);
        Check("same email", "Alex@example.org", false);
        Check("too long", new string('a', 129), false);
        PasswordCheck mismatch = new PasswordCheck("Winter lemon tree", "Winter lemon tree ", "", "");
        if (mismatch.Error == null) throw new Exception("mismatch");
        EmailRequest email = new EmailRequest { Email = "missing-domain@" };
        if (email.Validate() == null) throw new Exception("email");
        Console.WriteLine("PASS mismatch and email");
    }
}
