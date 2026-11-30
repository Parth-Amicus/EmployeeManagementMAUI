
using EmployeeManagementMAUI.ViewModels;

namespace EmployeeManagementMAUI.Views;

public partial class InspectionListListViewPage : ContentPage
{
    public InspectionListListViewPage(InspectionListViewModel viewModel)
    {
        InitializeComponent();

        // Reuse the same Inspection List ViewModel
        BindingContext = viewModel;
    }
}
