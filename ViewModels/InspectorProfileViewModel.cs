
using System.Diagnostics;
using System.Windows.Input;
using EmployeeManagementMAUI.Models;
using EmployeeManagementMAUI.Services.Interface;

namespace EmployeeManagementMAUI.ViewModels;

public class InspectorProfileViewModel : BaseViewModel
{
    public Inspector Inspector { get; set; }
    public ICommand EditCommand { get; }
    public ICommand LogoutCommand { get; }

    private readonly IAuthenticationService _authenticationService;

    private string _logoutMessage = string.Empty;

    public string LogoutMessage
    {
        get => _logoutMessage;
        set => SetProperty(ref _logoutMessage, value);
    }

    public InspectorProfileViewModel(
        IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;

        Inspector = new Inspector
        {
            Name = "Parth Singh",
            EmployeeId = "EM 30330305",
            Role = "Associate Analyst",
            Email = "parth@amicus.com",
            Phone = "+900 000 0000",
            Photo = "inspector_profile.jpg"
        };

        EditCommand = new Command(OnEdit);
        LogoutCommand = new Command(async () => await LogoutAsync());
    }

    private void OnEdit()
    {
        Debug.WriteLine("Edit Profile button clicked");
    }

    private async Task LogoutAsync()
    {
        try
        {
            LogoutMessage = string.Empty;

            // Remove the saved authentication token and expiry time
            await _authenticationService.SignOutAsync();

            // Return the user to the login page
            await Shell.Current.GoToAsync("//login");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Auth] Logout failed: {ex}");
            LogoutMessage = "Unable to log out right now please try again";
        }
    }
}
