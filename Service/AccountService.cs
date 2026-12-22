using Model;
using System.Net.Http.Json;
using System.Text.Json;

namespace Service;

public class AccountService
{
    // אותו לקוח שומר את עוגיית ההתחברות. אין דילוג על בדיקת תעודה.
    private readonly HttpClient client = new HttpClient(new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseProxy = false
    })
    {
        BaseAddress = GetAddress(),
        Timeout = TimeSpan.FromSeconds(15)
    };

    private static Uri GetAddress()
    {
        string? url = Environment.GetEnvironmentVariable("CARDEALERSHIP_AUTH_URL");
        if (string.IsNullOrWhiteSpace(url)) url = "https://localhost:7047";
        Uri address = new Uri(url.TrimEnd('/') + "/api/auth/");
        if (address.Scheme != Uri.UriSchemeHttps) throw new ArgumentException("HTTPS required");
        return address;
    }

    public Task<AccountResult> Forgot(EmailRequest request)
    {
        return Send("forgot", request);
    }
    public Task<AccountResult> VerifyCode(VerifyRequest request)
    {
        return Send("verify", request);
    }
    public Task<AccountResult> ResetPassword(ResetRequest request)
    {
        return Send("reset", request);
    }

    public Task<AccountResult> Login(LoginRequest request)
    {
        return Send("login", request);
    }
    public Task<AccountResult> Register(RegisterRequest request)
    {
        return Send("register", request);
    }
    public Task<AccountResult> Logout()
    {
        return Send("logout", new object());
    }

    private async Task<AccountResult> Send(string action, object request)
    {
        try
        {
            using HttpResponseMessage response = await client.PostAsJsonAsync(action, request);
            if ((int)response.StatusCode == 429)
                return new AccountResult("יותר מדי ניסיונות. אפשר לנסות שוב בעוד דקה");
            AccountResult? result = await response.Content.ReadFromJsonAsync<AccountResult>();
            if (result == null || string.IsNullOrWhiteSpace(result.Message))
                return new AccountResult("התקבלה תשובה לא תקינה מהשרת");
            if (response.IsSuccessStatusCode) return result;
            return new AccountResult(result.Message);
        }
        catch (TaskCanceledException)
        {
            return new AccountResult("השרת לא הגיב בזמן. נסו שוב");
        }
        catch (HttpRequestException)
        {
            return new AccountResult("אין חיבור לשרת. יש להפעיל את WebApplication1 עם HTTPS");
        }
        catch (JsonException)
        {
            return new AccountResult("התקבלה תשובה לא תקינה מהשרת");
        }
    }
}
