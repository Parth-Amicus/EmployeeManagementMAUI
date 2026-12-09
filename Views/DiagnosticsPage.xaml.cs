
using EmployeeManagementMAUI.Services;

namespace EmployeeManagementMAUI.Views
{
    public partial class DiagnosticsPage : ContentPage
    {
        private readonly ConnectivityService _connectivityService;

        public DiagnosticsPage(ConnectivityService connectivityService)
        {
            InitializeComponent();

            _connectivityService = connectivityService;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Display application information.
            AppVersionLabel.Text =
                $"App Version: {AppInfo.Current.VersionString}";

            BuildNumberLabel.Text =
                $"Build Number: {AppInfo.Current.BuildString}";

            // Display device information.
            PlatformLabel.Text =
                $"Platform: {DeviceInfo.Current.Platform}";

            OSVersionLabel.Text =
                $"Operating System: {DeviceInfo.Current.VersionString}";

            // Display current connectivity status.
            ConnectivityLabel.Text = _connectivityService.IsOnline
                ? "Internet: Connected"
                : "Internet: Offline";

            // Display local storage paths.
            DatabasePathLabel.Text =
                $"Database: {Path.Combine(FileSystem.AppDataDirectory, "EmployeeManagement.db3")}";

            LogFilePathLabel.Text =
                $"Log File: {Path.Combine(FileSystem.AppDataDirectory, "Logs", "app.log")}";
        }
    }
}
