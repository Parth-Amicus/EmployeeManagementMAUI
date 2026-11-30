
using EmployeeManagementMAUI.ViewModels;

namespace EmployeeManagementMAUI.Views;

public partial class DashboardPage : ContentPage
{
    private readonly DashboardViewModel _viewModel;

    public DashboardPage(DashboardViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;

        // Connect the Dashboard ViewModel to the page
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.RefreshInspectionsAsync();
    }

    // ── Navigation handlers ──────────────────────────────────────────────────

    /// <summary>
    /// Pushes InspectorProfilePage onto the Shell navigation stack.
    /// Triggered by tapping the circular profile icon in the header row.
    /// Shell shows a back-arrow automatically; no extra plumbing needed.
    /// </summary>
    private async void OnProfileIconTapped(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//profile");
    }

    /// <summary>
    /// Pushes InspectionListPage onto the Shell navigation stack.
    /// Triggered by tapping the "View All" button next to the section heading.
    /// </summary>
    private async void OnViewAllTapped(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//inspections");
    }

    private async void OnInspectionCardTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject bindable &&
            bindable.BindingContext is Models.Inspection inspection)
        {
            await Shell.Current.GoToAsync($"InspectionDetailPage?inspectionId={inspection.Id}");
        }
    }
}
