
using EmployeeManagementMAUI.Views;
using EmployeeManagementMAUI.Services.Interface;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Storage;

namespace EmployeeManagementMAUI
{
    public partial class AppShell : Shell
    {
        private const string LastSelectedTabKey = "last_selected_tab";

        private static readonly string[] TabRoutes =
            ["dashboard", "inspections", "profile"];

        private readonly IAuthenticationService _authenticationService;

        public AppShell(
            IServiceProvider serviceProvider,
            IAuthenticationService authenticationService)
        {
            InitializeComponent();

            _authenticationService = authenticationService;

            // Listen for navigation attempts
            Navigating += OnShellNavigating;

            // Continue tracking the selected tab
            Navigated += OnShellNavigated;

            LoginShellContent.ContentTemplate =
                new DataTemplate(() =>
                    serviceProvider.GetRequiredService<LoginPage>());

            DashboardShellContent.ContentTemplate =
                new DataTemplate(() =>
                    serviceProvider.GetRequiredService<DashboardPage>());

            InspectionsShellContent.ContentTemplate =
                new DataTemplate(() =>
                    serviceProvider.GetRequiredService<InspectionListPage>());

            ProfileShellContent.ContentTemplate =
                new DataTemplate(() =>
                    serviceProvider.GetRequiredService<InspectorProfilePage>());

            Routing.RegisterRoute(
                nameof(Views.InspectionDetailPage),
                typeof(Views.InspectionDetailPage));
            Routing.RegisterRoute(
                nameof(Views.EditInspectionPage),
                typeof(Views.EditInspectionPage));
            // Register the hidden developer diagnostics page
            Routing.RegisterRoute(
                nameof(DiagnosticsPage),
                typeof(DiagnosticsPage));
            Routing.RegisterRoute(
                nameof(ErrorPage),
                typeof(ErrorPage));
        }

        // Navigate to the last selected tab after successful authentication
        public Task NavigateToLastSelectedTabAsync()
        {
            var savedTab = Preferences.Get(
                LastSelectedTabKey,
                "dashboard");

            if (!TabRoutes.Contains(
                    savedTab,
                    StringComparer.Ordinal))
            {
                savedTab = "dashboard";
            }

            return GoToAsync($"//main/{savedTab}");
        }

        // Check authentication before allowing protected navigation
        private async void OnShellNavigating(
            object? sender,
            ShellNavigatingEventArgs e)
        {
            var targetLocation = e.Target.Location.OriginalString;

            // Login is the only page accessible without authentication.
            var firstRouteSegment = targetLocation.Split(
                new[] { '/', '?', '#' },
                StringSplitOptions.RemoveEmptyEntries)
                .FirstOrDefault();

            if (string.Equals(
                    firstRouteSegment,
                    "login",
                    StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            //deferral tells to wait 
            var deferral = e.GetDeferral();

            var redirectToLogin = false;

            try
            {
                var isSessionValid = await _authenticationService.IsSessionValidAsync();

                if (!isSessionValid)
                {
                    // Stop the requested navigation
                    e.Cancel();

                    redirectToLogin = true;
                }
            }
            catch
            {
                // If authentication cannot be verified
                // fail securely and do not allow protected navigation
                e.Cancel();

                redirectToLogin = true;
            }
            finally
            {
                // Complete the navigation check
                deferral.Complete();
            }

            // Redirect only after the original navigation is cancelled
            if (redirectToLogin)
            {
                await GoToAsync("//login");
            }
        }

        private void OnShellNavigated(
            object? sender,
            ShellNavigatedEventArgs e)
        {
            var routeSegments = e.Current.Location.OriginalString.Split(
                new[] { '/', '?', '#' },
                StringSplitOptions.RemoveEmptyEntries);

            var selectedTab = TabRoutes.FirstOrDefault(route =>
                routeSegments.Contains(route, StringComparer.Ordinal));

            if (selectedTab is not null)
            {
                Preferences.Set(LastSelectedTabKey, selectedTab);
            }
        }
    }
}
