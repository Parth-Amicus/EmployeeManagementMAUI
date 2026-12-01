
using EmployeeManagementMAUI.Repositories;
using EmployeeManagementMAUI.Services;
using EmployeeManagementMAUI.ViewModels;
using EmployeeManagementMAUI.Views;
using Microsoft.Extensions.Logging;

// configure and start the app - DI registration
namespace EmployeeManagementMAUI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("Poppins-Bold.ttf", "PoppinsBold");
                });

            // Register the selected inspection repository.
            // Change this one registration to switch implementations.


            //builder.Services.AddSingleton<IInspectionRepository, InMemoryInspectionRepository>();
            builder.Services.AddSingleton<IInspectionRepository, SQLiteInspectionRepository>();
            builder.Services.AddSingleton<InspectionBackupService>();
            builder.Services.AddSingleton<IAuthenticationService, AuthenticationService>();
            // SQLite must be Singleton because it manages a shared database connection.
            // If registered as Transient, multiple connections and initialization tasks
            // could be created, increasing the risk of database locking and conflicts.
            // To use SQLite, replace the InMemoryInspectionRepository registration above
            // with: AddSingleton<IInspectionRepository, SQLiteInspectionRepository>().

            // Register ViewModels
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<InspectionListViewModel>();
            builder.Services.AddTransient<NewInspectionViewModel>();
            builder.Services.AddTransient<InspectionDetailViewModel>();
            builder.Services.AddTransient<InspectorProfileViewModel>();
            builder.Services.AddTransient<LoginViewModel>();

            // Register Pages
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<InspectionListPage>();
            builder.Services.AddTransient<NewInspectionPage>();
            builder.Services.AddTransient<InspectionDetailPage>();
            builder.Services.AddTransient<InspectorProfilePage>();
            builder.Services.AddTransient<LoginPage>();

            builder.Services.AddSingleton<ConnectivityService>();
            builder.Services.AddTransient<InspectionSyncService>();
            builder.Services.AddSingleton<InspectionMappingService>();
            // Register the mock REST API service
            builder.Services.AddHttpClient<IApiService, ApiService>(client =>
            {
#if ANDROID
                client.BaseAddress = new Uri("http://10.0.2.2:3000/");
#else
    client.BaseAddress = new Uri("http://localhost:3000/");
#endif

                client.Timeout = TimeSpan.FromSeconds(30);
            });

            // AppShell is shared for the lifetime of the application.
            builder.Services.AddSingleton<AppShell>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
