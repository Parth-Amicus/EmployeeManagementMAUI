
using EmployeeManagementMAUI.ViewModels;

namespace EmployeeManagementMAUI.Views;

public partial class InspectorProfilePage : ContentPage
{
    public InspectorProfilePage(InspectorProfileViewModel viewModel)
    {
        InitializeComponent();

        // Connect the ViewModel to the View.
        BindingContext = viewModel;
    }
}
