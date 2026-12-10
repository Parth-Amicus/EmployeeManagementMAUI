
using EmployeeManagementMAUI.Models;
using EmployeeManagementMAUI.Repositories.Interface;
using EmployeeManagementMAUI.ViewModels.Commands;
using Microsoft.Maui.Media;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Devices;

namespace EmployeeManagementMAUI.ViewModels;

public class NewInspectionViewModel : BaseViewModel
{
    private string _title = string.Empty;
    private string _siteName = string.Empty;
    private string _inspectorName = string.Empty;
    private string _status = "Pending";
    private string _priority = "Medium";
    private DateTime _scheduledOn = DateTime.Today.AddHours(9);
    private string _notes = string.Empty;
    private string _validationMessage = string.Empty;

    private readonly IInspectionRepository _repository;

    private FileResult? _selectedPhoto; // actual selected file - later copied into permanent storage
    private string? _selectedPhotoPath;  // preview
    private string? _photoErrorMessage;

    public bool HasPhotoError => !string.IsNullOrWhiteSpace(PhotoErrorMessage);
    public bool HasSelectedPhoto => !string.IsNullOrWhiteSpace(SelectedPhotoPath);

    public string? SelectedPhotoPath
    {
        get => _selectedPhotoPath;
        set
        {
            if (SetProperty(ref _selectedPhotoPath, value))
            {
                OnPropertyChanged(nameof(HasSelectedPhoto));
            }
        }
    }

    public string? PhotoErrorMessage
    {
        get => _photoErrorMessage;
        set
        {
            if (SetProperty(ref _photoErrorMessage, value))
            {
                OnPropertyChanged(nameof(HasPhotoError));
            }
        }
    }

    public AsyncRelayCommand CapturePhotoCommand { get; }
    public AsyncRelayCommand PickPhotoCommand { get; }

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

    public bool HasChanges =>
        !string.IsNullOrWhiteSpace(Title) ||
        !string.IsNullOrWhiteSpace(SiteName) ||
        !string.IsNullOrWhiteSpace(InspectorName) ||
        !string.IsNullOrWhiteSpace(Notes);

    public AsyncRelayCommand SaveCommand { get; }

    public event EventHandler<Inspection>? Saved;

    public NewInspectionViewModel(IInspectionRepository repository)
    {
        _repository = repository;
        SaveCommand = new AsyncRelayCommand(SaveAsync);
        CapturePhotoCommand = new AsyncRelayCommand(CapturePhotoAsync);
        PickPhotoCommand = new AsyncRelayCommand(PickPhotoAsync);
    }
    //camera method
    private async Task CapturePhotoAsync()
    {
        try
        {
            PhotoErrorMessage = string.Empty;

            if (!MediaPicker.Default.IsCaptureSupported)
            {
                PhotoErrorMessage = "Camera capture is not supported on this device";
                return;
            }

            var photo = await MediaPicker.Default.CapturePhotoAsync();

            if (photo == null)
                return;

            _selectedPhoto = photo;
            SelectedPhotoPath = photo.FullPath;
        }
        catch (OperationCanceledException)
        {
            // User cancelled the camera operation
        }
        catch (FeatureNotSupportedException)
        {
            PhotoErrorMessage = "Camera is not supported on this device";
        }
        catch (PermissionException)
        {
            PhotoErrorMessage = "Camera permission was denied";
        }
        catch (Exception)
        {
            PhotoErrorMessage = "Unable to capture the photograph";
        }
    }

    //gallery method 
    private async Task PickPhotoAsync()
    {
        try
        {
            PhotoErrorMessage = string.Empty;

            var photo = await MediaPicker.Default.PickPhotoAsync();

            if (photo == null)
                return;

            _selectedPhoto = photo;
            SelectedPhotoPath = photo.FullPath;
        }
        catch (OperationCanceledException)
        {
            // User cancelled the gallery operation.
        }
        catch (PermissionException)
        {
            PhotoErrorMessage = "Gallery permission was denied";
        }
        catch (Exception)
        {
            PhotoErrorMessage = "Unable to select the photograph";
        }
    }

    private async Task SaveAsync()
    {
        ValidationMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Title))
        {
            ValidationMessage = "Title is required.";
            return;
        }

        if (string.IsNullOrWhiteSpace(SiteName))
        {
            ValidationMessage = "Site name is required.";
            return;
        }

        var inspection = new Inspection
        {
            Title = Title.Trim(),
            SiteName = SiteName.Trim(),
            InspectorName = InspectorName.Trim(),
            Status = Status,
            Priority = Priority,
            ScheduledOn = ScheduledOn,
            Notes = Notes.Trim()
        };
        inspection.PhotoPath = await SavePhotoPermanentlyAsync();
        await _repository.AddAsync(inspection);
        try
        {
            HapticFeedback.Default.Perform(HapticFeedbackType.Click);
        }
        catch (FeatureNotSupportedException)
        {
            //not supported
        }

        Saved?.Invoke(this, inspection);
    }

    private async Task<string?> SavePhotoPermanentlyAsync()
    {
        if (_selectedPhoto == null)
            return null;

        // Create a folder for inspection photographs
        var photosDirectory = Path.Combine(
            FileSystem.AppDataDirectory,
            "InspectionPhotos");

        Directory.CreateDirectory(photosDirectory);

        // Generate a unique filename
        var fileName = $"inspection_{Guid.NewGuid()}{Path.GetExtension(_selectedPhoto.FileName)}";

        var destinationPath = Path.Combine(
            photosDirectory,
            fileName);

        // Copy the selected photograph into permanent storage
        await using var sourceStream =
            await _selectedPhoto.OpenReadAsync();

        await using var destinationStream =
            File.Create(destinationPath);

        await sourceStream.CopyToAsync(destinationStream);

        return destinationPath;
    }

}
