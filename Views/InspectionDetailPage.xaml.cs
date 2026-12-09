using EmployeeManagementMAUI.ViewModels;

namespace EmployeeManagementMAUI.Views;

public partial class InspectionDetailPage : ContentPage
{
    private readonly InspectionDetailViewModel _viewModel;

    public InspectionDetailPage(InspectionDetailViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Reload inspection and notes whenever this page becomes visible
        if (!string.IsNullOrWhiteSpace(_viewModel.InspectionId))
        {
            await _viewModel.LoadInspectionAsync(_viewModel.InspectionId);
        }
    }
}