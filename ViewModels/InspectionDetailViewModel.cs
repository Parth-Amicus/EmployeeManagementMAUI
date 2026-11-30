
using EmployeeManagementMAUI.Models;
using EmployeeManagementMAUI.Repositories;

namespace EmployeeManagementMAUI.ViewModels;

[QueryProperty(nameof(InspectionId), "inspectionId")]
public class InspectionDetailViewModel : BaseViewModel
{
    private string _inspectionId = string.Empty;
    private Inspection? _inspection;
    private readonly IInspectionRepository _repository;

    public string InspectionId
    {
        get => _inspectionId;
        set
        {
            if (SetProperty(ref _inspectionId, value))
            {
                _ = LoadInspectionAsync(value);
            }
        }
    }

    public Inspection? Inspection
    {
        get => _inspection;
        set
        {
            SetProperty(ref _inspection, value);
            OnPropertyChanged(nameof(IsInspectionFound));
        }
    }

    public bool IsInspectionFound => Inspection is not null;

    public InspectionDetailViewModel(IInspectionRepository repository)
    {
        _repository = repository;
    }

    private async Task LoadInspectionAsync(string inspectionId)
    {
        if (int.TryParse(inspectionId, out var id))
        {
            Inspection = await _repository.GetByIdAsync(id);
        }
        else
        {
            Inspection = null;
        }
    }
}
