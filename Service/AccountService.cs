using Model;
using System.Net.Http.Json;
using System.Text.Json;

namespace Service;

public class AccountService
{
    // One local client keeps the authentication cookie until logout.
    private readonly HttpClient client = new(new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseProxy = false
    })
    {
        BaseAddress = new Uri("http://localhost:5047/api/auth/"),
        Timeout = TimeSpan.FromSeconds(15)
    };

    public Task<AccountResult> Login(LoginRequest request) => Send("login", request);
    public Task<AccountResult> Register(RegisterRequest request) => Send("register", request);
    public Task<AccountResult> Logout() => Send("logout", new { });

    private async Task<AccountResult> Send<T>(string action, T request)
    {
        try
        {
            using var response = await client.PostAsJsonAsync(action, request);
            if ((int)response.StatusCode == 429)
                return new AccountResult("יותר מדי ניסיונות. אפשר לנסות שוב בעוד דקה");
            var result = await response.Content.ReadFromJsonAsync<AccountResult>();
            if (result == null || string.IsNullOrWhiteSpace(result.Message))
                return new AccountResult("התקבלה תשובה לא תקינה מהשרת");
            return response.IsSuccessStatusCode ? result : new AccountResult(result.Message);
        }
        catch (TaskCanceledException)
        {
            return new AccountResult("השרת לא הגיב בזמן. נסו שוב");
        }
        catch (HttpRequestException)
        {
            return new AccountResult("אין חיבור לשרת. יש להפעיל את WebApplication1 במצב http");
        }
        catch (JsonException)
        {
            return new AccountResult("התקבלה תשובה לא תקינה מהשרת");
        }
    }
}


