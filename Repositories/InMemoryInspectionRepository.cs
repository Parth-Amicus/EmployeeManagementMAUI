
using EmployeeManagementMAUI.Models;
using EmployeeManagementMAUI.Repositories.Interface;
using EmployeeManagementMAUI.Services;

namespace EmployeeManagementMAUI.Repositories;

public class InMemoryInspectionRepository : IInspectionRepository
{
    // temporary inmemory collection of inspections
    private readonly List<Inspection> _inspections;

    public InMemoryInspectionRepository()
    {
        // Temporarily reuse the existing sample data
        // We will remove this dependency when we complete the migration
        _inspections = InspectionService.GetInspections().ToList();
    }

    public Task<List<Inspection>> GetAllAsync()
    {
        // Return a copy so callers cannot directly modify our internal list
        return Task.FromResult(_inspections.ToList());
    }

    public Task ReplaceAllAsync(IReadOnlyCollection<Inspection> inspections)
    {
        _inspections.Clear();
        _inspections.AddRange(inspections);

        return Task.CompletedTask;
    }

    public Task<Inspection?> GetByIdAsync(int id)
    {
        var inspection = _inspections.FirstOrDefault(item => item.Id == id);

        return Task.FromResult(inspection);
    }

    public Task AddAsync(Inspection inspection)
    {
        // Generate a new ID for the inspection
        inspection.Id = _inspections.Count == 0? 1: _inspections.Max(item => item.Id) + 1;
        inspection.PendingSync = true;
        _inspections.Add(inspection);
        
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Inspection inspection)
    {
        var existingInspection = _inspections.FirstOrDefault(
            item => item.Id == inspection.Id);

        if (existingInspection is not null)
        {
            existingInspection.ApiId = inspection.ApiId;
            existingInspection.PendingSync = true;
            existingInspection.Title = inspection.Title;
            existingInspection.SiteName = inspection.SiteName;
            existingInspection.Status = inspection.Status;
            existingInspection.Priority = inspection.Priority;
            existingInspection.ScheduledOn = inspection.ScheduledOn;
            existingInspection.InspectorName = inspection.InspectorName;
            existingInspection.Notes = inspection.Notes;
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var inspection = _inspections.FirstOrDefault(item => item.Id == id);

        if (inspection is not null)
        {
            _inspections.Remove(inspection);
        }

        return Task.CompletedTask;
    }

    //////////////////NOTES////////////////////////
    ///

    // Temporarily stores notes in memory
    private readonly List<Note> _notes = new();

    public Task<List<Note>> GetNotesAsync(int inspectionId)
    {
        var notes = _notes
            .Where(note => note.InspectionId == inspectionId)
            .ToList();

        return Task.FromResult(notes);
    }

    public Task AddNoteAsync(Note note)
    {
        note.Id = _notes.Count == 0
            ? 1
            : _notes.Max(item => item.Id) + 1;

        note.CreatedOn = DateTime.Now;

        _notes.Add(note);

        return Task.CompletedTask;
    }

    public Task UpdateNoteAsync(Note note)
    {
        var existingNote = _notes.FirstOrDefault(
            item => item.Id == note.Id);

        if (existingNote is not null)
        {
            existingNote.Content = note.Content;
            existingNote.UpdatedOn = DateTime.Now;
        }

        return Task.CompletedTask;
    }

    public Task DeleteNoteAsync(int noteId)
    {
        var note = _notes.FirstOrDefault(
            item => item.Id == noteId);

        if (note is not null)
        {
            _notes.Remove(note);
        }

        return Task.CompletedTask;
    }
    public Task<List<Inspection>> GetPendingSyncAsync()
    {
        var pendingInspections = _inspections
            .Where(inspection => inspection.PendingSync)
            .ToList();

        return Task.FromResult(pendingInspections);
    }
    public Task MarkAsSyncedAsync(Inspection inspection)
    {
        var existingInspection = _inspections.FirstOrDefault(
            item => item.Id == inspection.Id);

        if (existingInspection is not null)
        {
            existingInspection.ApiId = inspection.ApiId;
            existingInspection.PendingSync = false;
        }

        return Task.CompletedTask;
    }
    public Task MergeFromApiAsync(
    IReadOnlyCollection<Inspection> apiInspections)
    {
        foreach (var apiInspection in apiInspections)
        {
            if (string.IsNullOrWhiteSpace(apiInspection.ApiId))
                continue;

            var existingInspection = _inspections.FirstOrDefault(
                item => item.ApiId == apiInspection.ApiId);

            if (existingInspection is null)
            {
                apiInspection.Id = _inspections.Count == 0
                    ? 1
                    : _inspections.Max(item => item.Id) + 1;

                apiInspection.PendingSync = false;

                _inspections.Add(apiInspection);
            }
            else if (!existingInspection.PendingSync)
            {
                // Update existing inspection without changing its local ID.
                apiInspection.Id = existingInspection.Id;
                apiInspection.PendingSync = false;

                var index = _inspections.IndexOf(existingInspection);
                _inspections[index] = apiInspection;
            }
        }

        return Task.CompletedTask;
    }
}
