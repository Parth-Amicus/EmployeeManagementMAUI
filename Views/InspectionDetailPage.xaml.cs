
using EmployeeManagementMAUI.ViewModels;

namespace EmployeeManagementMAUI.Views;

public partial class InspectionDetailPage : ContentPage
{
    public InspectionDetailPage(InspectionDetailViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}
