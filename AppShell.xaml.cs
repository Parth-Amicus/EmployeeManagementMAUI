
using EmployeeManagementMAUI.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Storage;

namespace EmployeeManagementMAUI
{
    public partial class AppShell : Shell
    {
        private const string LastSelectedTabKey = "last_selected_tab";
        private static readonly string[] TabRoutes = ["dashboard", "inspections", "profile"];

        public AppShell(IServiceProvider serviceProvider)
        {
            InitializeComponent();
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
        }

        public Task NavigateToLastSelectedTabAsync()
        {
            var savedTab = Preferences.Get(LastSelectedTabKey, "dashboard");
            if (!TabRoutes.Contains(savedTab, StringComparer.Ordinal))
                savedTab = "dashboard";

            return GoToAsync($"//main/{savedTab}");
        }

        private void OnShellNavigated(object? sender, ShellNavigatedEventArgs e)
        {
            var routeSegments = e.Current.Location.OriginalString.Split(
                new[] { '/', '?', '#' },
                StringSplitOptions.RemoveEmptyEntries);
            var selectedTab = TabRoutes.FirstOrDefault(route =>
                routeSegments.Contains(route, StringComparer.Ordinal));

            if (selectedTab is not null &&
                TabRoutes.Contains(selectedTab, StringComparer.Ordinal))
            {
                Preferences.Set(LastSelectedTabKey, selectedTab);
            }
        }
    }
}
