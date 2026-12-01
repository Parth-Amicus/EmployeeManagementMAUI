
using EmployeeManagementMAUI.Repositories;

namespace EmployeeManagementMAUI.Services;

public class InspectionSyncService
{
    private readonly IInspectionRepository _repository;
    private readonly IApiService _apiService;
    private static readonly SemaphoreSlim _syncLock = new(1, 1);

    public InspectionSyncService(
        IInspectionRepository repository,
        IApiService apiService)
    {
        _repository = repository;
        _apiService = apiService;
    }

    public async Task SyncPendingInspectionsAsync()
    {
        // Allow only one synchronization operation at a time.
        await _syncLock.WaitAsync();

        try
        {
            var pendingInspections = await _repository.GetPendingSyncAsync();

            foreach (var inspection in pendingInspections)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(inspection.ApiId))
                    {
                        var createdInspection =
                            await _apiService.CreateInspectionAsync(inspection);

                        inspection.ApiId = createdInspection.ApiId;
                    }
                    else
                    {
                        await _apiService.UpdateInspectionAsync(inspection);
                    }

                    await _repository.MarkAsSyncedAsync(inspection);

                    System.Diagnostics.Debug.WriteLine(
                        $"[SYNC SUCCESS] Local ID: {inspection.Id}, " +
                        $"API ID: {inspection.ApiId}, " +
                        $"PendingSync: {inspection.PendingSync}");
                }
                catch (ApiException)
                {
                    // Keep the inspection pending if synchronization fails.
                }
            }
        }
        finally
        {
            _syncLock.Release();
        }
    }
}
