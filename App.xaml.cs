
using EmployeeManagementMAUI.Services;
using System.Diagnostics;

// application initialization and lifecycle 
namespace EmployeeManagementMAUI
{
    public partial class App : Application // App class inherited from the MAUI Application Class
    {
        private readonly InspectionSyncService _syncService;
        private readonly IServiceProvider _serviceProvider;

        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent(); // loads the xaml resources associated with app.xaml

            _serviceProvider = serviceProvider;
            _syncService = serviceProvider.GetRequiredService<InspectionSyncService>();

            var connectivityService = _serviceProvider
    .GetRequiredService<ConnectivityService>();

            // Start synchronization whenever internet connectivity returns.
            connectivityService.NetworkStatusChanged += isOnline =>
            {
                if (isOnline)
                {
                    _ = SyncPendingInspectionsAsync();
                }
            };

            // Also synchronize when the app starts with internet available.
            if (connectivityService.IsOnline)
            {
                _ = SyncPendingInspectionsAsync();
            }
        }
        private async Task SyncPendingInspectionsAsync()
        {
            try
            {
                await _syncService.SyncPendingInspectionsAsync();
            }
            catch (Exception)
            {
                // Keep the app running if synchronization fails
            }
        }

        protected override Window CreateWindow(IActivationState? activationState) // creates app window 
        {
            // Resolve AppShell through Dependency Injection.
            var appShell = _serviceProvider.GetRequiredService<AppShell>();

            var window = new Window(appShell); // a window whose content is our navigation shell 

            window.Created += (sender, args) =>
            {
                Debug.WriteLine("[Lifecycle] Window Created");
            };

            window.Activated += (sender, args) =>
            {
                Debug.WriteLine("[Lifecycle] Window Activated");
            };

            window.Deactivated += (sender, args) =>
            {
                Debug.WriteLine("[Lifecycle] Window Deactivated");
            };

            window.Stopped += (sender, args) =>
            {
                Debug.WriteLine("[Lifecycle] Window Stopped");
            };

            window.Resumed += (sender, args) =>
            {
                Debug.WriteLine("[Lifecycle] Window Resumed");
            };

            window.Destroying += (sender, args) =>
            {
                Debug.WriteLine("[Lifecycle] Window Destroying");
            };

            return window;
        }
    }
}
