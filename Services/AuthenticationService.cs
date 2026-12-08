
using EmployeeManagementMAUI.Services.Interface;
using Microsoft.Maui.Storage;

namespace EmployeeManagementMAUI.Services;

public sealed class AuthenticationService : IAuthenticationService
{
    private const string TokenKey = "auth_token";
    private const string ExpiryKey = "auth_token_expiry";

    private const string ValidEmail = "abc@abc.com";
    private const string ValidPassword = "12345678";

    private static readonly TimeSpan TokenValidity = TimeSpan.FromMinutes(5);

    public async Task<bool> SignInAsync(string email, string password)
    {
        // Check the entered credentials against the hardcoded values
        if (!AreCredentialsValid(email, password))
            return false;

        // Generate a random token 
        var token = Guid.NewGuid().ToString();

        // compares expiry using utc rather than relying on device local time zone
        var expiryTime = DateTimeOffset.UtcNow.Add(TokenValidity);

        // Store the token and expiry time securely
        await SecureStorage.SetAsync(TokenKey, token);
        await SecureStorage.SetAsync(
            ExpiryKey,
            expiryTime.ToString("O"));  // o stores in round trip format so it does not loose precision

        return true;
    }

    public async Task<bool> TryRestoreSessionAsync()
    {
        return await IsSessionValidAsync();
    }

    public async Task<bool> IsSessionValidAsync()
    {
        var token = await SecureStorage.GetAsync(TokenKey);
        var expiryValue = await SecureStorage.GetAsync(ExpiryKey);

        // A missing token or expiry means there is no valid session
        if (string.IsNullOrWhiteSpace(token) ||
            string.IsNullOrWhiteSpace(expiryValue))
        {
            await SignOutAsync();
            return false;
        }

        // Check whether the stored expiry value is valid
        if (!DateTimeOffset.TryParse(
                expiryValue,
                out var expiryTime))
        {
            await SignOutAsync();
            return false;
        }

        // Reject expired tokens
        if (DateTimeOffset.UtcNow >= expiryTime)
        {
            await SignOutAsync();
            return false;
        }

        return true;
    }

    public Task SignOutAsync()
    {
        SecureStorage.Remove(TokenKey);
        SecureStorage.Remove(ExpiryKey);

        return Task.CompletedTask; 
    }

    private static bool AreCredentialsValid(
        string email,
        string password) =>string.Equals( email, ValidEmail,StringComparison.Ordinal) &&
        string.Equals(password,ValidPassword,StringComparison.Ordinal);
}
