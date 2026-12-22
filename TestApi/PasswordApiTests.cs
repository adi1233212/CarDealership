using Service;
using Model;

namespace TestApi;

public static class PasswordApiTests
{
    // בדיקות אלו שולחות רק קלט שצריך להידחות. אין בקשה לשליחת מייל.
    public static async Task Run()
    {
        IApi api = new RentCarApi();
        RegisterRequest request = new RegisterRequest
        {
            Name = "Test Profile",
            Email = "test-" + Guid.NewGuid().ToString("N") + "@example.invalid",
            Password = "short",
            ConfirmPassword = "short"
        };
        AccountResult result = await api.Register(request);
        if (result.Success || result.Message != request.Validate()) throw new Exception("Short password API");
        request.Password = "Password123456789!";
        request.ConfirmPassword = request.Password;
        result = await api.Register(request);
        if (result.Success || result.Message != request.Validate()) throw new Exception("Common password API");

        ResetRequest reset = new ResetRequest
        {
            Email = request.Email,
            Password = "testing different words",
            ConfirmPassword = "testing different words"
        };
        result = await api.ResetPassword(reset);
        if (result.Success || !result.Message.Contains("האימות אינו תקף")) throw new Exception("Token required");
        Console.WriteLine("PASS API rejected short, common and missing reset token");
    }
}
