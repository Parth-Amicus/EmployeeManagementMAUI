
using EmployeeManagementMAUI.Models;
using EmployeeManagementMAUI.Repositories.Interface;
using EmployeeManagementMAUI.ViewModels.Commands;

namespace EmployeeManagementMAUI.ViewModels;

[QueryProperty(nameof(InspectionId), "inspectionId")] // receives the ID passed through shell nav
public class EditInspectionViewModel : BaseViewModel
{
    private readonly IInspectionRepository _repository;

    private string _inspectionId = string.Empty;
    private Inspection? _inspection;

    private string _title = string.Empty;
    private string _siteName = string.Empty;
    private string _inspectorName = string.Empty;
    private string _status = "Pending";
    private string _priority = "Medium";
    private DateTime _scheduledOn = DateTime.Today;
    private string _notes = string.Empty;
    private string _validationMessage = string.Empty;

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
        set => SetProperty(ref _inspection, value);
    }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string SiteName
    {
        get => _siteName;
        set => SetProperty(ref _siteName, value);
    }

    public string InspectorName
    {
        get => _inspectorName;
        set => SetProperty(ref _inspectorName, value);
    }

    public string Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public string Priority
    {
        get => _priority;
        set => SetProperty(ref _priority, value);
    }

    public DateTime ScheduledOn
    {
        get => _scheduledOn;
        set => SetProperty(ref _scheduledOn, value);
    }

    public string Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

    public string ValidationMessage
    {
        get => _validationMessage;
        set => SetProperty(ref _validationMessage, value);
    }

    public AsyncRelayCommand SaveCommand { get; }

    public event EventHandler<Inspection>? Saved;

    public EditInspectionViewModel(IInspectionRepository repository)
    {
        _repository = repository;

        SaveCommand = new AsyncRelayCommand(SaveAsync);
    }

    private async Task LoadInspectionAsync(string inspectionId)
    {
        if (!int.TryParse(inspectionId, out int id))
            return;

        Inspection = await _repository.GetByIdAsync(id);

        if (Inspection == null)
        {
            ValidationMessage = "Inspection could not be found";
            return;
        }

        // Populate the form with the existing inspection values
        Title = Inspection.Title;
        SiteName = Inspection.SiteName;
        InspectorName = Inspection.InspectorName;
        Status = Inspection.Status;
        Priority = Inspection.Priority;
        ScheduledOn = Inspection.ScheduledOn;
        Notes = Inspection.Notes;
    }

    private async Task SaveAsync()
    {
        ValidationMessage = string.Empty;

        if (Inspection == null)
        {
            ValidationMessage = "Inspection could not be found";
            return;
        }

        if (string.IsNullOrWhiteSpace(Title))
        {
            ValidationMessage = "Title is required";
            return;
        }

        if (string.IsNullOrWhiteSpace(SiteName))
        {
            ValidationMessage = "Site name is required";
            return;
        }

        // Update the existing object instead of creating a new one
        Inspection.Title = Title.Trim();
        Inspection.SiteName = SiteName.Trim();
        Inspection.InspectorName = InspectorName.Trim();
        Inspection.Status = Status;
        Inspection.Priority = Priority;
        Inspection.ScheduledOn = ScheduledOn;
        Inspection.Notes = Notes.Trim();

        await _repository.UpdateAsync(Inspection);

        Saved?.Invoke(this, Inspection);
    }
}
