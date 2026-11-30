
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

        // Create the SQLite connection
        _database = new SQLiteAsyncConnection(databasePath);

        // Create the Inspections table if it doesn't already exist
        _initializationTask = _database.CreateTableAsync<Inspection>();
    }

    public async Task<List<Inspection>> GetAllAsync()
    {
        await _initializationTask;

        return await _database.Table<Inspection>().ToListAsync();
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
}
