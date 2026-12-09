
using EmployeeManagementMAUI.ViewModels;

namespace EmployeeManagementMAUI.Views;

public partial class EditInspectionPage : ContentPage
{
    private readonly EditInspectionViewModel _viewModel;

    public EditInspectionPage(EditInspectionViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _viewModel.Saved += OnSaved;

        BindingContext = _viewModel;
    }

    private async void OnSaved(object? sender, Models.Inspection inspection)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
