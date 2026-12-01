
using EmployeeManagementMAUI.Models;
namespace EmployeeManagementMAUI.Repositories;

public interface IInspectionRepository
{
    //operations that inspection repo must implement
   // Task means operation complete async 
    Task<List<Inspection>> GetAllAsync();
    Task ReplaceAllAsync(IReadOnlyCollection<Inspection> inspections);
    Task<Inspection?> GetByIdAsync(int id);
    Task AddAsync(Inspection inspection);
    Task UpdateAsync(Inspection inspection);
    Task DeleteAsync(int id);

    // Note operations
    Task<List<Note>> GetNotesAsync(int inspectionId);
    Task AddNoteAsync(Note note);
    Task UpdateNoteAsync(Note note);
    Task DeleteNoteAsync(int noteId);
}
