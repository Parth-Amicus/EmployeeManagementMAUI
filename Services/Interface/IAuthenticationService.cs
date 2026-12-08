
namespace EmployeeManagementMAUI.Services.Interface;

public interface IAuthenticationService
{
    Task<bool> SignInAsync(string email, string password);
    Task<bool> TryRestoreSessionAsync();
    Task<bool> IsSessionValidAsync(); // check whether valid session exist
    Task SignOutAsync(); // removes saved session
}
