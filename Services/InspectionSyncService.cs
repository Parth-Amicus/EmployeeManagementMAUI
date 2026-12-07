using EmployeeManagementMAUI.Repositories.Interface;
using EmployeeManagementMAUI.Services.Interface;
using System.Diagnostics;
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
#if ANDROID
        Android.Util.Log.Info("InspectionSync", "Synchronization started.");
#endif

        await _syncLock.WaitAsync();

        try
        {
            var pendingInspections = await _repository.GetPendingSyncAsync();

#if ANDROID
            Android.Util.Log.Info(
                "InspectionSync",
                $"Pending inspections found: {pendingInspections.Count}");
#endif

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

#if ANDROID
                    Android.Util.Log.Info(
                        "InspectionSync",
                        $"[SYNC SUCCESS] Local ID: {inspection.Id}, " +
                        $"API ID: {inspection.ApiId}, " +
                        $"PendingSync: {inspection.PendingSync}");
#endif
                }
                catch (ApiException ex)
                {
#if ANDROID
                    Android.Util.Log.Error(
                        "InspectionSync",
                        $"[SYNC FAILED] Local ID: {inspection.Id}, Error: {ex.Message}");
#endif
                }
            }
        }
        finally
        {
            _syncLock.Release();
        }
    }

}
