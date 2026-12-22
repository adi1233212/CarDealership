using System.Net;
using System.Net.Mail;

namespace WebApplication1;

// הממשק מאפשר לבדוק את הזרימה בלי לשלוח דואר אמיתי בבדיקות.
public interface IResetMail
{
    bool Ready { get; }
    Task Send(string email, string code, CancellationToken cancellation);
}

public class ResetMail : IResetMail
{
    private readonly string host;
    private readonly string user;
    private readonly string secret;

    public ResetMail(IConfiguration config)
    {
        string? hostSetting = config["Mail:Host"];
        if (hostSetting == null) hostSetting = "";
        host = hostSetting;
        string? userSetting = config["Mail:User"];
        if (userSetting == null) userSetting = "";
        user = userSetting;
        string? secretSetting = config["Mail:Password"];
        if (secretSetting == null) secretSetting = "";
        secret = secretSetting;
    }

    public bool Ready
    {
        get
        {
            return !string.IsNullOrWhiteSpace(host) && MailAddress.TryCreate(user, out MailAddress? address)
                && !string.IsNullOrWhiteSpace(secret);
        }
    }

    public async Task Send(string email, string code, CancellationToken cancellation)
    {
        using MailMessage message = new MailMessage();
        message.From = new MailAddress(user, "CarDealership");
        message.To.Add(new MailAddress(email));
        message.Subject = "איפוס סיסמה ב־CarDealership";
        message.Body = "קוד האימות שלך הוא " + code +
            "\nהקוד תקף לעשר דקות ולשימוש אחד. אין למסור אותו לאחרים." +
            "\nאם לא ביקשת איפוס, אפשר להתעלם מההודעה.";
        // השרת חייב לתמוך ב־STARTTLS. אין מעבר לחיבור לא מוצפן.
        using SmtpClient client = new SmtpClient(host, 587);
        client.EnableSsl = true;
        client.Credentials = new NetworkCredential(user, secret);
        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        timeout.CancelAfter(TimeSpan.FromSeconds(20));
        await client.SendMailAsync(message, timeout.Token);
    }
}
