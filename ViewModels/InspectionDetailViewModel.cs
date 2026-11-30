
using System.Collections.ObjectModel;

using EmployeeManagementMAUI.Models;
using EmployeeManagementMAUI.Repositories;
using EmployeeManagementMAUI.ViewModels.Commands;

namespace EmployeeManagementMAUI.ViewModels;

[QueryProperty(nameof(InspectionId), "inspectionId")]
public class InspectionDetailViewModel : BaseViewModel
{
    private string _inspectionId = string.Empty;
    private Inspection? _inspection;
    private readonly IInspectionRepository _repository;

    // Notes properties
    private string _newNoteContent = string.Empty;
    private int? _editingNoteId;
    private Note? _selectedNote;
    private Note? _editingNote;
    public bool IsEditing => EditingNote is not null;
    private Note? EditingNote
    {
        get => _editingNote;
        set
        {
            if (SetProperty(ref _editingNote, value))
            {
                OnPropertyChanged(nameof(IsEditing));
            }
        }
    }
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

    // Holds all notes belonging to the current inspection.
    public ObservableCollection<Note> Notes { get; } = new();

    public string NewNoteContent
    {
        get => _newNoteContent;
        set => SetProperty(ref _newNoteContent, value);
    }

    // Stores the ID of the note currently being edited.
    public int? EditingNoteId
    {
        get => _editingNoteId;
        set
        {
            if (SetProperty(ref _editingNoteId, value))
            {
                OnPropertyChanged(nameof(IsEditingNote));
            }
        }
    }

    public bool IsEditingNote => EditingNoteId.HasValue;

    // The note selected for editing or deletion.
    public Note? SelectedNote
    {
        get => _selectedNote;
        set => SetProperty(ref _selectedNote, value);
    }

    // Commands
    public AsyncRelayCommand SaveNoteCommand { get; }
    public AsyncRelayCommand EditNoteCommand { get; }
    public AsyncRelayCommand DeleteNoteCommand { get; }
    public AsyncRelayCommand CancelEditNoteCommand { get; }

    public InspectionDetailViewModel(IInspectionRepository repository)
    {
        _repository = repository;

        SaveNoteCommand = new AsyncRelayCommand(SaveNoteAsync);
        EditNoteCommand = new AsyncRelayCommand(EditNoteAsync);
        DeleteNoteCommand = new AsyncRelayCommand(DeleteNoteAsync);
        CancelEditNoteCommand = new AsyncRelayCommand(CancelEditNoteAsync);
    }

    // Loads the selected inspection and its notes.
    private async Task LoadInspectionAsync(string inspectionId)
    {
        if (int.TryParse(inspectionId, out var id))
        {
            Inspection = await _repository.GetByIdAsync(id);
            await LoadNotesAsync(id);
        }
        else
        {
            Inspection = null;
            Notes.Clear();
        }
    }

    // Gets all notes for the current inspection.
    private async Task LoadNotesAsync(int inspectionId)
    {
        var notes = await _repository.GetNotesAsync(inspectionId);

        Notes.Clear();

        foreach (var note in notes)
        {
            Notes.Add(note);
        }
    }

    // Adds a new note or updates an existing note.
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

        NewNoteContent = string.Empty;
        EditingNoteId = null;
        SelectedNote = null;

        await LoadNotesAsync(inspectionId);
    }

    // Copies the selected note into the input field for editing.
    private Task EditNoteAsync(object? parameter)
    {
        if (parameter is Note note)
        {
            SelectedNote = note;
            EditingNote = note;
            NewNoteContent = note.Content;
        }

        return Task.CompletedTask;
    }

    // Deletes the selected note.
    private async Task DeleteNoteAsync(object? parameter)
    {
        if (parameter is not Note note)
            return;

        await _repository.DeleteNoteAsync(note.Id);

        if (int.TryParse(InspectionId, out var id))
        {
            SelectedNote = null;
            EditingNote = null;
            NewNoteContent = string.Empty;

            await LoadNotesAsync(id);
        }
    }

    // Cancels the current edit operation.
    private Task CancelEditNoteAsync()
    {
        NewNoteContent = string.Empty;
        EditingNoteId = null;
        SelectedNote = null;

        return Task.CompletedTask;
    }
}
