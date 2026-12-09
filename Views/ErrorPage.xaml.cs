
namespace EmployeeManagementMAUI.Views
{
    public partial class ErrorPage : ContentPage
    {
        public ErrorPage()
        {
            InitializeComponent();
        }

        private async void OnReturnToDashboardClicked(
            object sender,
            EventArgs e)
        {
            // Return to the dashboard after an error.
            await Shell.Current.GoToAsync("//main/dashboard");
        }
    }
}
