
using System.Collections.ObjectModel;
using EmployeeManagementMAUI.Models;
using EmployeeManagementMAUI.Repositories.Interface;
using EmployeeManagementMAUI.ViewModels.Commands;
using Microsoft.Extensions.DependencyInjection;
namespace EmployeeManagementMAUI.ViewModels;

public class DashboardViewModel : BaseViewModel
{
    // Hardcoded summary counts for the dashboard
    public int TotalInspections { get; set; } = 24;
    public int PendingInspections { get; set; } = 8;
    public int InProgressInspections { get; set; } = 6;
    public int CompletedInspections { get; set; } = 10;

    // ObservableCollection notifies the UI when items are added or removed
    public ObservableCollection<Inspection> TodaysInspections { get; set; } = new();

    public AsyncRelayCommand OpenNewInspectionCommand { get; }

    private readonly IInspectionRepository _repository;
    private readonly IServiceProvider _serviceProvider;
    public DashboardViewModel(
        IInspectionRepository repository,
        IServiceProvider serviceProvider)
    {
        _repository = repository;
        _serviceProvider = serviceProvider;

        OpenNewInspectionCommand = new AsyncRelayCommand(OpenNewInspectionAsync);
    }

    public async Task RefreshInspectionsAsync()
    {
        var inspections = await _repository.GetAllAsync();

        TodaysInspections = new ObservableCollection<Inspection>(
            inspections
                .Where(inspection => inspection.ScheduledOn.Date == DateTime.Today)
                .Take(3));

        OnPropertyChanged(nameof(TodaysInspections));
    }

    private async Task OpenNewInspectionAsync()
    {
        if (Shell.Current is not null)
        {
            var newInspectionPage =
                _serviceProvider.GetRequiredService<Views.NewInspectionPage>();

            await Shell.Current.Navigation.PushModalAsync(newInspectionPage);
        }
    }
}
