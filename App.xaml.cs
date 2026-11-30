
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;

// application initialization and lifecycle 
namespace EmployeeManagementMAUI
{
    public partial class App : Application // App class inherited from the MAUI Application Class
    {
        private readonly IServiceProvider _serviceProvider;

        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent(); // loads the xaml resources associated with app.xaml

            _serviceProvider = serviceProvider;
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
