using EmployeeManagementMAUI.Services.Interface;
using Microsoft.Maui.Storage;

namespace EmployeeManagementMAUI.Services;

public sealed class AuthenticationService : IAuthenticationService
{
    private const string EmailKey = "auth_email";
    private const string PasswordKey = "auth_password";
    private const string ValidEmail = "abc@abc.com";
    private const string ValidPassword = "12345678";

    public async Task<bool> SignInAsync(string email, string password)
    {
        if (!AreCredentialsValid(email, password))
            return false;

        await SecureStorage.SetAsync(EmailKey, email);
        await SecureStorage.SetAsync(PasswordKey, password);
        return true;
    }

    public async Task<bool> TryRestoreSessionAsync()
    {
        var email = await SecureStorage.GetAsync(EmailKey);
        var password = await SecureStorage.GetAsync(PasswordKey);

        if (email is null && password is null)
            return false;

        if (email is null || password is null || !AreCredentialsValid(email, password))
        {
            SecureStorage.Remove(EmailKey);
            SecureStorage.Remove(PasswordKey);
            return false;
        }

        return true;
    }

    private static bool AreCredentialsValid(string email, string password) =>
        string.Equals(email, ValidEmail, StringComparison.Ordinal) &&
        string.Equals(password, ValidPassword, StringComparison.Ordinal);
}
