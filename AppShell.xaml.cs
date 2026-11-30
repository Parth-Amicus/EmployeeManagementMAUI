
using EmployeeManagementMAUI.Views;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManagementMAUI
{
    public partial class AppShell : Shell
    {
        public AppShell(IServiceProvider serviceProvider)
        {
            InitializeComponent();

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
    }
}
