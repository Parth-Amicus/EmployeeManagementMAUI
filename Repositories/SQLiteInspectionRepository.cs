
using EmployeeManagementMAUI.Models;
using EmployeeManagementMAUI.Repositories.Interface;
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
            "Inspections.db");
    System.Diagnostics.Debug.WriteLine($"Database Path: {databasePath}");


        // Create the SQLite connection
        _database = new SQLiteAsyncConnection(databasePath);

        // Create the Inspections table if it doesn't already exist
        _initializationTask = InitializeDatabaseAsync();
    }
    // Creates both database tables before repository operations begin
    private async Task InitializeDatabaseAsync()
    {
        await _database.CreateTableAsync<Inspection>(); // create db table based on the properties defined in Inspection
        await _database.CreateTableAsync<Note>();
    }

    public async Task<List<Inspection>> GetAllAsync()
    {
        await _initializationTask;
        // retrive all the records and convert them to list 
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
        // Mark the new inspection for synchronization
        inspection.PendingSync = true;
        await _database.InsertAsync(inspection);
    }

    public async Task UpdateAsync(Inspection inspection)
    {
        
        await _initializationTask;
        inspection.PendingSync = true;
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

    //retrives inspection pending for sync
    public async Task<List<Inspection>> GetPendingSyncAsync()
    {
        await _initializationTask;

        return await _database.Table<Inspection>()
            .Where(inspection => inspection.PendingSync) // return only whose pending async is true
            .ToListAsync();
    }

    public async Task MarkAsSyncedAsync(Inspection inspection)
    {
        await _initializationTask;

      
        inspection.PendingSync = false;

        await _database.UpdateAsync(inspection);
    }

    //combies remote api records wirh local sqlite records 

    public async Task MergeFromApiAsync(IReadOnlyCollection<Inspection> apiInspections)
    {
        await _initializationTask;

        await _database.RunInTransactionAsync(connection =>
        {
            // Load all local inspections once.
            var localInspections = connection.Table<Inspection>().ToList();

            // Create an in-memory lookup using API IDs.
            var localByApiId = localInspections
                .Where(x => !string.IsNullOrWhiteSpace(x.ApiId))
                .GroupBy(x => x.ApiId!)
                .ToDictionary(
                    group => group.Key,
                    group => group.First(),
                    StringComparer.Ordinal);

            foreach (var apiInspection in apiInspections)
            {
                // Ignore records without a remote ID.
                if (string.IsNullOrWhiteSpace(apiInspection.ApiId))
                    continue;

                // Find the corresponding local inspection.
                localByApiId.TryGetValue(
                    apiInspection.ApiId,
                    out var localInspection);

                if (localInspection == null)
                {
                    // This inspection exists remotely but not locally.
                    apiInspection.Id = 0;
                    apiInspection.PendingSync = false;

                    connection.Insert(apiInspection);

                    // Add the inserted inspection to the lookup.
                    localByApiId[apiInspection.ApiId] = apiInspection;
                }
                else if (!localInspection.PendingSync)
                {
                    // Update local data without changing its SQLite ID.
                    apiInspection.Id = localInspection.Id;
                    apiInspection.PendingSync = false;

                    // Preserve the photograph stored in local app storage.
                    apiInspection.PhotoPath = localInspection.PhotoPath;

                    connection.Update(apiInspection);

                    // Update the in-memory lookup.
                    localByApiId[apiInspection.ApiId] = apiInspection;
                }

                // If PendingSync is true, preserve the local changes.
            }
        });
    }


}
