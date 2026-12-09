
using System.Collections.ObjectModel;
using EmployeeManagementMAUI.Views;
using EmployeeManagementMAUI.Models;
using EmployeeManagementMAUI.Repositories.Interface;
using EmployeeManagementMAUI.ViewModels.Commands;

namespace EmployeeManagementMAUI.ViewModels;

public class InspectionDetailViewModel : BaseViewModel, IQueryAttributable
{
    private string _inspectionId = string.Empty;
    private Inspection? _inspection;
    private readonly IInspectionRepository _repository;

    private string _newNoteContent = string.Empty; // temp hold the text entered by the user 
    private int? _editingNoteId;
    private bool _isNoteEditorVisible;
    public bool HasPhoto =>!string.IsNullOrWhiteSpace(Inspection?.PhotoPath);
    public bool IsEditing => EditingNoteId.HasValue;
    public bool IsNoteEditorVisible
    {
        get => _isNoteEditorVisible;
        private set => SetProperty(ref _isNoteEditorVisible, value);
    }
    public bool HasNotes => Notes.Count > 0;
    public bool IsNotesEmpty => !HasNotes;
    public string NoteEditorTitle => IsEditing ? "Edit note" : "Add a note";
    public string SaveNoteButtonText => IsEditing ? "Save changes" : "Add note";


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
            OnPropertyChanged(nameof(HasPhoto));
            OnPropertyChanged(nameof(IsInspectionFound));
        }
    }

    public bool IsInspectionFound => Inspection is not null;

    // Holds all notes belonging to the current inspection
    public ObservableCollection<Note> Notes { get; } = new();

    public string NewNoteContent
    {
        get => _newNoteContent;
        set => SetProperty(ref _newNoteContent, value);
    }

    public int? EditingNoteId
    {
        get => _editingNoteId;
        set
        {
            if (SetProperty(ref _editingNoteId, value))
            {
                OnPropertyChanged(nameof(IsEditing));
                OnPropertyChanged(nameof(NoteEditorTitle));
                OnPropertyChanged(nameof(SaveNoteButtonText));
            }
        }
    }

    public AsyncRelayCommand SaveNoteCommand { get; }
    public AsyncRelayCommand AddNewNoteCommand { get; }
    public AsyncRelayCommand EditNoteCommand { get; }
    public AsyncRelayCommand DeleteNoteCommand { get; }
    public AsyncRelayCommand CancelEditNoteCommand { get; }
    public AsyncRelayCommand EditInspectionCommand { get; }
    public InspectionDetailViewModel(IInspectionRepository repository)
    {
        _repository = repository;
        EditInspectionCommand = new AsyncRelayCommand(EditInspectionAsync);
        SaveNoteCommand = new AsyncRelayCommand(SaveNoteAsync);
        AddNewNoteCommand = new AsyncRelayCommand(AddNewNoteAsync);
        EditNoteCommand = new AsyncRelayCommand(EditNoteAsync);
        DeleteNoteCommand = new AsyncRelayCommand(DeleteNoteAsync);
        CancelEditNoteCommand = new AsyncRelayCommand(CancelEditNoteAsync);
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("inspectionId", out var value))
            return;

        var inspectionId = value?.ToString();
        if (!string.IsNullOrWhiteSpace(inspectionId))
        {
            InspectionId = inspectionId;
        }
    }

    private async Task EditInspectionAsync()
    {
        if (Inspection == null)
            return;

        await Shell.Current.GoToAsync(
            $"{nameof(EditInspectionPage)}?inspectionId={Inspection.Id}");
    }

    private Task AddNewNoteAsync()
    {
        NewNoteContent = string.Empty;
        EditingNoteId = null;
        IsNoteEditorVisible = true;

        return Task.CompletedTask;
    }

    // Loads the selected inspection and its notes
    public async Task LoadInspectionAsync(string inspectionId)
    {
        ResetNoteEditor();

        if (int.TryParse(inspectionId, out var id))
        {
            Inspection = await _repository.GetByIdAsync(id);
            await LoadNotesAsync(id);
        }
        else
        {
            Inspection = null;
            Notes.Clear();
            NotifyNotesChanged();
        }
    }

    private async Task LoadNotesAsync(int inspectionId)
    {
        var notes = await _repository.GetNotesAsync(inspectionId);

        Notes.Clear();

        foreach (var note in notes)
        {
            Notes.Add(note);
        }

        NotifyNotesChanged();
    }

    private async Task SaveNoteAsync()
    {
        if (string.IsNullOrWhiteSpace(NewNoteContent))
            return;

        if (!int.TryParse(InspectionId, out var inspectionId))
            return;

        if (EditingNoteId.HasValue)
        {
            var existingNote = Notes.FirstOrDefault(
                note => note.Id == EditingNoteId.Value);

            if (existingNote is null)
                return;

            existingNote.Content = NewNoteContent.Trim();

            await _repository.UpdateNoteAsync(existingNote);
        }
        else
        {
            var newNote = new Note
            {
                InspectionId = inspectionId,
                Content = NewNoteContent.Trim()
            };

            await _repository.AddNoteAsync(newNote);
        }

        ResetNoteEditor();

        await LoadNotesAsync(inspectionId);
    }

    private Task EditNoteAsync(object? parameter)
    {
        if (parameter is Note note)
        {
            EditingNoteId = note.Id;
            NewNoteContent = note.Content;
            IsNoteEditorVisible = true;
        }

        return Task.CompletedTask;
    }

    private async Task DeleteNoteAsync(object? parameter)
    {
        if (parameter is not Note note)
            return;

        await _repository.DeleteNoteAsync(note.Id);

        if (int.TryParse(InspectionId, out var id))
        {
            ResetNoteEditor();

            await LoadNotesAsync(id);
        }
    }

    private Task CancelEditNoteAsync()
    {
        ResetNoteEditor();

        return Task.CompletedTask;
    }

    private void ResetNoteEditor()
    {
        NewNoteContent = string.Empty;
        EditingNoteId = null;
        IsNoteEditorVisible = false;
    }

    private void NotifyNotesChanged()
    {
        OnPropertyChanged(nameof(HasNotes));
        OnPropertyChanged(nameof(IsNotesEmpty));
    }
}
