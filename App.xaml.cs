
using EmployeeManagementMAUI.Services;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
// application initialization and lifecycle 
namespace EmployeeManagementMAUI
{
    public partial class App : Application // App class inherited from the MAUI Application Class
    {
        private readonly InspectionSyncService _syncService;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<App> _logger;
        public App(IServiceProvider serviceProvider ,ILogger<App> logger)
        {
            InitializeComponent(); // loads the xaml resources associated with app.xaml
            _logger = logger;
            _logger.LogInformation("App Started");
            RegisterGlobalExceptionHandlers();
            _serviceProvider = serviceProvider;
            _syncService = serviceProvider.GetRequiredService<InspectionSyncService>();

            var connectivityService = _serviceProvider.GetRequiredService<ConnectivityService>();

            // Start synchronization whenever internet connectivity returns
            connectivityService.NetworkStatusChanged += isOnline =>
            {
                if (isOnline)
                {
                    _ = SyncPendingInspectionsAsync();
                }
            };

            // Also synchronize when the app starts with internet available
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

                _logger.LogInformation(
                    "Inspection synchronization completed successfully");
            }
            catch (Exception ex)
            {
                // Keep the app running if synchronization fails
                _logger.LogError(
                    ex,
                    "An unexpected error occurred during inspection synchronization");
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

        private void RegisterGlobalExceptionHandlers()
        {
            // Handle unexpected exceptions that are not caught elsewhere
            AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
            {
                if (args.ExceptionObject is Exception exception)
                {
                    _logger.LogCritical(
                        exception,
                        "An unhandled application exception occurred");
                }
                else
                {
                    _logger.LogCritical(
                        "An unhandled non-exception error occurred");
                }
            };

            // Handle exceptions from asynchronous tasks that were never observed
            TaskScheduler.UnobservedTaskException += (sender, args) =>
            {
                _logger.LogError(
                    args.Exception,
                    "An unobserved asynchronous task exception occurred");

                // Mark the exception as observed to prevent process termination
                // due to this unobserved task exception.
                args.SetObserved();
            };
        }
    }
}
