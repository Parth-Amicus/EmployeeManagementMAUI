
using EmployeeManagementMAUI.Repositories;
using EmployeeManagementMAUI.Repositories.Interface;
using EmployeeManagementMAUI.Services;
using EmployeeManagementMAUI.Services.Interface;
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

        


            //builder.Services.AddSingleton<IInspectionRepository, InMemoryInspectionRepository>();
            builder.Services.AddSingleton<IInspectionRepository, SQLiteInspectionRepository>();
            builder.Services.AddSingleton<InspectionBackupService>(); //handles exporting and importing
            builder.Services.AddSingleton<IAuthenticationService, AuthenticationService>();
            // SQLite must be Singleton because it manages a shared database connection
            // If registered as Transient, multiple connections and initialization tasks
            // could be created, increasing the risk of database locking and conflicts
         

            // Register ViewModels
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<InspectionListViewModel>();
            builder.Services.AddTransient<NewInspectionViewModel>();
            builder.Services.AddTransient<InspectionDetailViewModel>();
            builder.Services.AddTransient<InspectorProfileViewModel>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<EditInspectionViewModel>();

            // Register Pages
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<InspectionListPage>();
            builder.Services.AddTransient<NewInspectionPage>();
            builder.Services.AddTransient<InspectionDetailPage>();
            builder.Services.AddTransient<InspectorProfilePage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<EditInspectionPage>();
            builder.Services.AddTransient<DiagnosticsPage>();
            builder.Services.AddTransient<ErrorPage>();

            builder.Services.AddSingleton<ConnectivityService>();// detects network connectivity
            builder.Services.AddTransient<InspectionSyncService>();// sync pending local changes with api
            builder.Services.AddSingleton<InspectionMappingService>(); // converts bw inspection and dto
            
            
            // Register the mock REST API service
            builder.Services.AddHttpClient<IApiService, ApiService>(client =>
            {
#if ANDROID
                client.BaseAddress = new Uri("http://10.0.2.2:3000/");
#else
                client.BaseAddress = new Uri("http://localhost:3000/");
#endif

                client.Timeout = TimeSpan.FromSeconds(30); // http req shloud not wait longer 
            });

            // AppShell is shared for the lifetime of the application
            builder.Services.AddSingleton<AppShell>();

            // Configure application logging
            builder.Logging.SetMinimumLevel(LogLevel.Debug);

            // Save application logs to a local file
            builder.Logging.AddProvider(new FileLoggerProvider());

#if DEBUG
            // Display logs in Visual Studio's Debug Output window.
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
