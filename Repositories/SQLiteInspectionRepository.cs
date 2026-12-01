
using EmployeeManagementMAUI.Models;
using EmployeeManagementMAUI.Services;
using SQLite;

namespace EmployeeManagementMAUI.Repositories;

public class SQLiteInspectionRepository : IInspectionRepository
{
    private readonly SQLiteAsyncConnection _database;

    // Makes sure the database table is created before any operation runs
    private readonly Task _initializationTask;

    public SQLiteInspectionRepository()
    {
        // Get a permanent location for the database on the device
        string databasePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "EmployeeManagement.db3");
    System.Diagnostics.Debug.WriteLine($"Database Path: {databasePath}");

        // Create the SQLite connection
        _database = new SQLiteAsyncConnection(databasePath);

        // Create the Inspections table if it doesn't already exist
        _initializationTask = InitializeDatabaseAsync();
    }
    // Creates both database tables before repository operations begin.
    private async Task InitializeDatabaseAsync()
    {
        await _database.CreateTableAsync<Inspection>();
        await _database.CreateTableAsync<Note>();
    }

    public async Task<List<Inspection>> GetAllAsync()
    {
        await _initializationTask;

        return await _database.Table<Inspection>().ToListAsync();
    }

    public async Task ReplaceAllAsync(IReadOnlyCollection<Inspection> inspections)
    {
        await _initializationTask;

        await _database.RunInTransactionAsync(connection =>
        {
            connection.DeleteAll<Inspection>();
            connection.InsertAll(inspections);
        });
    }

    public async Task<Inspection?> GetByIdAsync(int id)
    {
        await _initializationTask;

        return await _database.Table<Inspection>()
            .Where(inspection => inspection.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task AddAsync(Inspection inspection)
    {
        await _initializationTask;

        await _database.InsertAsync(inspection);
    }

    public async Task UpdateAsync(Inspection inspection)
    {
        await _initializationTask;

        await _database.UpdateAsync(inspection);
    }

    public async Task DeleteAsync(int id)
    {
        await _initializationTask;

        await _database.DeleteAsync<Inspection>(id);
    }

    public async Task<List<Note>> GetNotesAsync(int inspectionId)
    {
        await _initializationTask;

        return await _database.Table<Note>()
            .Where(note => note.InspectionId == inspectionId)
            .ToListAsync();
    }

    public async Task AddNoteAsync(Note note)
    {
        await _initializationTask;

        note.CreatedOn = DateTime.Now;

        await _database.InsertAsync(note);
    }

    public async Task UpdateNoteAsync(Note note)
    {
        await _initializationTask;

        note.UpdatedOn = DateTime.Now;

        await _database.UpdateAsync(note);
    }

    public async Task DeleteNoteAsync(int noteId)
    {
        await _initializationTask;

        await _database.DeleteAsync<Note>(noteId);
    }

}
