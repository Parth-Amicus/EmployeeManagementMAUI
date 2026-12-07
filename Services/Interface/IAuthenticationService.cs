namespace EmployeeManagementMAUI.Services.Interface;

public interface IAuthenticationService
{
    Task<bool> SignInAsync(string email, string password);
    Task<bool> TryRestoreSessionAsync();
}
