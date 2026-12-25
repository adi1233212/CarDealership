using System.Security.Cryptography;
using System.Text;
using System.Threading.Channels;
using Model;
using ViewModel;

namespace WebApplication1;

// מתאים לשרת יחיד. המידע בזיכרון נמחק בהפעלה מחדש.
public class PasswordReset : BackgroundService
{
    private class Entry
    {
        public string Email = "";
        public int Id;
        public string Name = "";
        public string Stamp = "";
        public byte[] Code = Array.Empty<byte>();
        public byte[] Token = Array.Empty<byte>();
        public DateTimeOffset Until;
        public DateTimeOffset NextSend;
        public int Attempts;
    }

    private readonly AccountDB db;
    private readonly IResetMail mail;
    private readonly TimeProvider clock;
    private readonly ILogger<PasswordReset> logger;
    // הנעילה מונעת משתי בקשות להשתמש באותו אישור בו זמנית.
    private readonly object gate = new object();
    // לכל כתובת יש בקשה אחת. התור מחזיק לכל היותר 50 בקשות שמחכות למשלוח.
    private readonly Dictionary<string, Entry> entries = new Dictionary<string, Entry>();
    private readonly Channel<Entry> queue = Channel.CreateBounded<Entry>(50);
    private readonly byte[] key = RandomNumberGenerator.GetBytes(32);

    public PasswordReset(AccountDB db, IResetMail mail, TimeProvider clock, ILogger<PasswordReset> logger)
    {
        this.db = db;
        this.mail = mail;
        this.clock = clock;
        this.logger = logger;
    }

    // HMAC הוא מנגנון מוכן. בלי המפתח שבזיכרון לא ניתן לבדוק ניחושים על הקוד השמור.
    private byte[] Digest(string value)
    {
        return HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(value));
    }

    public string Stamp(string storedPassword)
    {
        return Convert.ToBase64String(Digest("session:" + storedPassword));
    }

    public bool Request(string email)
    {
        if (!mail.Ready) return false;
        lock (gate)
        {
            DateTimeOffset now = clock.GetUtcNow();
            // מפנים גם בקשות לכתובות לא קיימות.
            List<string> keys = new List<string>(entries.Keys);
            for (int i = 0; i < keys.Count; i++)
            {
                Entry old = entries[keys[i]];
                if (old.Until <= now && old.NextSend <= now) entries.Remove(keys[i]);
            }

            if (entries.TryGetValue(email, out Entry? current))
            {
                if (current.NextSend > now || current.Token.Length > 0) return true;
            }
            Entry item = new Entry { Email = email, NextSend = now.AddMinutes(1), Until = now.AddMinutes(10) };
            if (!queue.Writer.TryWrite(item)) return false;
            entries[email] = item;
            return true;
        }
    }

    // גם כתובת לא מוכרת נכנסת לתור. משך תשובת ה־API לא תלוי במשלוח או במסד.
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (await queue.Reader.WaitToReadAsync(stoppingToken))
        {
            Entry item = await queue.Reader.ReadAsync(stoppingToken);
            string email = item.Email;
            lock (gate)
            {
                if (!entries.TryGetValue(email, out Entry? current) || item != current) continue;
            }
            try
            {
                StoredAccount? found = db.Find(email);
                if (found == null) continue;
                Account account = found.User;
                string destination = account.Email.Trim().ToLowerInvariant();
                if (destination != email) continue;

                string code = RandomNumberGenerator.GetInt32(100000000).ToString("D8");
                lock (gate)
                {
                    if (item.Until <= clock.GetUtcNow() || item.Attempts >= 5) continue;
                    item.Id = account.Id;
                    item.Name = account.Name;
                    item.Stamp = Stamp(found.Password);
                }
                await mail.Send(destination, code, stoppingToken);
                // קוד נפתח לאימות רק אחרי שמערכת הדואר קיבלה את ההודעה.
                lock (gate)
                {
                    if (item.Attempts < 5) item.Code = Digest("code:" + code);
                }
            }
            catch (Exception ex)
            {
                lock (gate)
                {
                    item.Code = Array.Empty<byte>();
                    item.Token = Array.Empty<byte>();
                }
                // בלי כתובת, קוד, סיסמה או תוכן החריגה ביומן.
                logger.LogError("Reset request failed: {Category}", ex.GetType().Name);
            }
        }
    }

    public AccountResult Verify(string email, string code)
    {
        AccountResult invalid = new AccountResult("הקוד שגוי או פג תוקף. אפשר לבקש קוד חדש");
        lock (gate)
        {
            if (!entries.TryGetValue(email, out Entry? item) || item.Until <= clock.GetUtcNow()
                || item.Token.Length > 0 || item.Attempts >= 5) return invalid;
            if (string.IsNullOrEmpty(code) || code.Length != 8 ||
                !CryptographicOperations.FixedTimeEquals(item.Code, Digest("code:" + code)))
            {
                item.Attempts++;
                if (item.Attempts == 5)
                {
                    item.Code = Array.Empty<byte>();
                    item.NextSend = item.Until;
                }
                return invalid;
            }

            // מרגע האימות אין שימוש נוסף בקוד. הלקוח מקבל אישור אקראי קצר מועד.
            string token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            item.Token = Digest("token:" + token);
            item.Code = Array.Empty<byte>();
            item.Until = clock.GetUtcNow().AddMinutes(5);
            return new AccountResult("הקוד אומת", success: true)
                { ResetToken = token, VerifiedName = item.Name };
        }
    }

    public AccountResult Finish(ResetRequest request)
    {
        AccountResult invalid = new AccountResult("האימות אינו תקף. יש לבקש קוד חדש");
        if (string.IsNullOrEmpty(request.Token) || request.Token.Length != 64) return invalid;
        Entry item;
        lock (gate)
        {
            if (!entries.TryGetValue(request.Email, out Entry? current) || current.Until <= clock.GetUtcNow()
                || !CryptographicOperations.FixedTimeEquals(current.Token, Digest("token:" + request.Token)))
                return invalid;
            item = current;
        }

        StoredAccount? found = db.Find(request.Email);
        if (found == null || found.User.Id != item.Id || Stamp(found.Password) != item.Stamp)
            return invalid;
        PasswordCheck check = new PasswordCheck(request.Password, request.ConfirmPassword,
            found.User.Name, request.Email);
        if (check.Error.Length > 0) return new AccountResult(check.Error);
        string hash = PasswordStorage.Hash(request.Email, request.Password);
        lock (gate)
        {
            // בדיקה חוזרת מונעת שתי בקשות מקבילות עם אותו אישור.
            if (!entries.TryGetValue(request.Email, out Entry? current) || current != item ||
                item.Until <= clock.GetUtcNow()) return invalid;
            entries.Remove(request.Email);
        }
        if (!db.UpgradePassword(item.Id, found.Password, hash, found.User.Email))
            return invalid;
        return new AccountResult("הסיסמה שונתה בהצלחה. אפשר להתחבר", success: true);
    }
}
