
using System.Collections.ObjectModel;
using System.Diagnostics;
using EmployeeManagementMAUI.Models;
using EmployeeManagementMAUI.Services;
using EmployeeManagementMAUI.ViewModels.Commands;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Storage;
using SQLite;
using System.Text.Json;
using EmployeeManagementMAUI.Services.Interface;
using EmployeeManagementMAUI.Repositories.Interface;
namespace EmployeeManagementMAUI.ViewModels;

public class InspectionListViewModel : BaseViewModel
{
    private const string StatusFilterPreferenceKey = "inspection_status_filter";
    private const string AllStatuses = "All";

    // holds the command 
    private AsyncRelayCommand? _loadInspectionsCommand; //initial load
    private AsyncRelayCommand? _refreshInspectionsCommand; // for pull to refresh

    // Private fields
    private readonly IInspectionRepository _repository;
    private readonly InspectionBackupService _backupService;
    private bool _hasSearchResults;
    private string _searchText = string.Empty;
    private string _selectedStatusFilter = AllStatuses;
    private bool _isBusy; // tracks whether an operation is running
    private bool _isLoading; // controls initial loading indicator
    private bool _isRefreshing; // control pull refresh indicator
    private readonly IServiceProvider _serviceProvider;
    private readonly ConnectivityService _connectivityService;
    private readonly IApiService _apiService;
    private readonly InspectionSyncService _syncService;

    // Holds all inspection records
    public ObservableCollection<Inspection> Inspections { get; set; }

    // Holds inspections matching the search text
    public ObservableCollection<Inspection> FilteredInspections { get; set; }

    public ObservableCollection<Inspection> TodaysInspections { get; set; } = new();
    public AsyncRelayCommand OpenNewInspectionCommand { get; }
    public AsyncRelayCommand ExportInspectionsCommand { get; }
    public AsyncRelayCommand ImportInspectionsCommand { get; }
    public IReadOnlyList<string> StatusFilters { get; } =
        new[] { AllStatuses, "Pending", "In Progress", "Completed" };

    public string SelectedStatusFilter
    {
        get => _selectedStatusFilter;
        set
        {
            if (!StatusFilters.Contains(value, StringComparer.Ordinal))
                return;

            if (SetProperty(ref _selectedStatusFilter, value))
            {
                Preferences.Set(StatusFilterPreferenceKey, value);
                ApplySearchFilter();
            }
        }
    }

    // Stores the text entered by the user
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                ApplySearchFilter();
            }
        }
    }

    public bool HasSearchResults
    {
        get => _hasSearchResults;
        set
        {
            if (SetProperty(ref _hasSearchResults, value)) // set property check whether the value has changed 
                OnPropertyChanged(nameof(ShowEmptyState));
        }
    }

    // Empty state appears only when loading is complete
    // and no matching inspections are available
    public bool ShowEmptyState => !IsBusy && !HasSearchResults;

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
            {
                OnPropertyChanged(nameof(ShowEmptyState));
                _loadInspectionsCommand?.NotifyCanExecuteChanged();
                _refreshInspectionsCommand?.NotifyCanExecuteChanged();
                ExportInspectionsCommand?.NotifyCanExecuteChanged();
                ImportInspectionsCommand?.NotifyCanExecuteChanged();
            }
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public bool IsRefreshing
    {
        get => _isRefreshing;
        set => SetProperty(ref _isRefreshing, value);
    }

    // Commands exposed to the View
    public AsyncRelayCommand LoadInspectionsCommand =>
        _loadInspectionsCommand ??= new AsyncRelayCommand(
            LoadInspectionAsync,
            () => !IsBusy);

    public AsyncRelayCommand RefreshInspectionsCommand =>
        _refreshInspectionsCommand ??= new AsyncRelayCommand(
            RefreshInspectionAsync,
            () => !IsBusy); // allows refreshing only when another command is not running

    private bool _isOffline;

    public bool IsOffline
    {
        get => _isOffline;
        set => SetProperty(ref _isOffline, value);
    }

    public InspectionListViewModel(
        InspectionSyncService syncService,
        ConnectivityService connectivityService,
        IApiService apiService,
        IInspectionRepository repository,
        InspectionBackupService backupService,
        IServiceProvider serviceProvider)
    {
        _syncService = syncService;
        _repository = repository;
        _apiService = apiService;
        _backupService = backupService;
        _serviceProvider = serviceProvider;
        _connectivityService = connectivityService;

        IsOffline = !_connectivityService.IsOnline;

        _connectivityService.NetworkStatusChanged += isOnline =>
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsOffline = !isOnline;
            });
        };
        // list which will notify the ui when items are added
        Inspections = new ObservableCollection<Inspection>();

        FilteredInspections = new ObservableCollection<Inspection>();

        var savedStatusFilter = Preferences.Get(StatusFilterPreferenceKey, AllStatuses);
        _selectedStatusFilter = StatusFilters.Contains(savedStatusFilter, StringComparer.Ordinal)
            ? savedStatusFilter
            : AllStatuses;

        OpenNewInspectionCommand = new AsyncRelayCommand(OpenNewInspectionAsync);
        ExportInspectionsCommand = new AsyncRelayCommand(
            ExportInspectionsAsync,
            () => !IsBusy);
        ImportInspectionsCommand = new AsyncRelayCommand(
            ImportInspectionsAsync,
            () => !IsBusy);

        // Start the first load through the command pipeline so re-entry protection is used consistently
        LoadInspectionsCommand.Execute(null);
    }

    public async Task LoadInspectionAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            IsLoading = true;

            // Load locally stored inspections first.
            var inspections = await _repository.GetAllAsync();

            Inspections.Clear();

            foreach (var inspection in inspections)
            {
                Inspections.Add(inspection);
            }

            ApplySearchFilter();
            await RefreshInspectionsAsync();

            // Refresh data from the API in the background
            _ = RefreshFromApiAsync();
        }
        finally
        {
            IsLoading = false;
            IsBusy = false;
        }
    }

    private async Task RefreshFromApiAsync()
    {
        // Do not call the API when there is no internet connection
        if (!_connectivityService.IsOnline)
            return;

        var totalStopwatch = Stopwatch.StartNew();

        try
        {
            // 1. Measure API download
            var downloadStopwatch = Stopwatch.StartNew();

            // Fetch the latest inspections from the API.
            var apiInspections = await _apiService.GetInspectionsAsync();

            downloadStopwatch.Stop();

            Debug.WriteLine(
                $"[PERFORMANCE] API download: {downloadStopwatch.ElapsedMilliseconds} ms");
            Debug.WriteLine(
                $"[PERFORMANCE] API records received: {apiInspections.Count}");

            // 2. Measure SQLite merge
            var mergeStopwatch = Stopwatch.StartNew();

            // Merge API data into SQLite without overwriting pending local changes
            await _repository.MergeFromApiAsync(apiInspections);

            mergeStopwatch.Stop();

            Debug.WriteLine(
                $"[PERFORMANCE] SQLite merge: {mergeStopwatch.ElapsedMilliseconds} ms");

            // 3. Measure SQLite reload
            var reloadStopwatch = Stopwatch.StartNew();

            // Read the updated data from SQLite.
            var latestInspections = await _repository.GetAllAsync();

            reloadStopwatch.Stop();

            Debug.WriteLine(
                $"[PERFORMANCE] SQLite reload: {reloadStopwatch.ElapsedMilliseconds} ms");

            // 4. Measure UI collection update and filtering
            var uiStopwatch = Stopwatch.StartNew();

            // Update the UI with the latest local data.
            Inspections.Clear();

            foreach (var inspection in latestInspections)
            {
                Inspections.Add(inspection);
            }

            ApplySearchFilter();
            await RefreshInspectionsAsync();

            uiStopwatch.Stop();

            Debug.WriteLine(
                $"[PERFORMANCE] First UI update: {uiStopwatch.ElapsedMilliseconds} ms");

            // 5. Measure pending synchronization
            var syncStopwatch = Stopwatch.StartNew();

            // Send any locally saved changes that are waiting to sync
            await _syncService.SyncPendingInspectionsAsync();

            syncStopwatch.Stop();

            Debug.WriteLine(
                $"[PERFORMANCE] Pending sync: {syncStopwatch.ElapsedMilliseconds} ms");

            // 6. Measure final SQLite reload and UI update
            var finalStopwatch = Stopwatch.StartNew();

            // Reload SQLite to reflect synchronization changes
            var syncedInspections = await _repository.GetAllAsync();

            Inspections.Clear();

            foreach (var inspection in syncedInspections)
            {
                Inspections.Add(inspection);
            }

            ApplySearchFilter();
            await RefreshInspectionsAsync();

            finalStopwatch.Stop();

            Debug.WriteLine(
                $"[PERFORMANCE] Final reload and UI update: {finalStopwatch.ElapsedMilliseconds} ms");
        }
        catch (ApiException)
        {
            // Keep displaying SQLite data if the API refresh fails
        }
        finally
        {
            totalStopwatch.Stop();

            Debug.WriteLine(
                $"[PERFORMANCE] Detailed API refresh total: {totalStopwatch.ElapsedMilliseconds} ms");
        }
    }



    public async Task RefreshInspectionAsync()
    {
        if (IsBusy)
            return;

        var totalStopwatch = Stopwatch.StartNew();

        try
        {
            IsBusy = true;
            IsRefreshing = true;

            // 1 Measure SQLite loading
            var databaseStopwatch = Stopwatch.StartNew();

            var inspections = await _repository.GetAllAsync();

            databaseStopwatch.Stop();

            Debug.WriteLine(
                $"[PERFORMANCE] SQLite loading: {databaseStopwatch.ElapsedMilliseconds} ms");

            Inspections.Clear();

            foreach (var inspection in inspections)
            {
                Inspections.Add(inspection);
            }

            // 2 Measure search and filtering
            var filterStopwatch = Stopwatch.StartNew();

            ApplySearchFilter();

            filterStopwatch.Stop();

            Debug.WriteLine(
                $"[PERFORMANCE] Search/filter: {filterStopwatch.ElapsedMilliseconds} ms");

            // 3 Measure existing inspection refresh
            var inspectionRefreshStopwatch = Stopwatch.StartNew();

            await RefreshInspectionsAsync();

            inspectionRefreshStopwatch.Stop();

            Debug.WriteLine(
                $"[PERFORMANCE] Inspection refresh: {inspectionRefreshStopwatch.ElapsedMilliseconds} ms");

            // 4 Measure API refresh and merge
            var apiStopwatch = Stopwatch.StartNew();

            await RefreshFromApiAsync();

            apiStopwatch.Stop();

            Debug.WriteLine(
                $"[PERFORMANCE] API refresh and merge: {apiStopwatch.ElapsedMilliseconds} ms");
        }
        finally
        {
            totalStopwatch.Stop();

            Debug.WriteLine(
                $"[PERFORMANCE] Total refresh: {totalStopwatch.ElapsedMilliseconds} ms");

            IsRefreshing = false;
            IsBusy = false;
        }
    }


    private void ApplySearchFilter()
    {
        // Clear the previous search results
        FilteredInspections.Clear();

        // Find inspections matching the search text
        var filteredItems = Inspections.Where(inspection =>
            (string.IsNullOrWhiteSpace(SearchText) ||
             inspection.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
             inspection.SiteName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
             inspection.InspectorName.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) &&
            (SelectedStatusFilter == AllStatuses ||
             string.Equals(inspection.Status, SelectedStatusFilter, StringComparison.OrdinalIgnoreCase)));

        // Add matching inspections to the collection displayed by the UI
        foreach (var inspection in filteredItems)
        {
            FilteredInspections.Add(inspection);
        }

        // Check whether the search returned any results
        HasSearchResults = FilteredInspections.Count > 0;
    }

    private async Task OpenNewInspectionAsync()
    {
        if (Shell.Current is not null)
        {
            var newInspectionPage =
                _serviceProvider.GetRequiredService<Views.NewInspectionPage>();

            await Shell.Current.Navigation.PushModalAsync(newInspectionPage);
        }
    }

    private async Task ExportInspectionsAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            await _backupService.ExportAsync();
            await Shell.Current.DisplayAlertAsync(
                "Export complete",
                $"Inspections were exported to:\n{_backupService.BackupFilePath}",
                "OK");
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException or SQLiteException)
        {
            await Shell.Current.DisplayAlertAsync("Export failed", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task ImportInspectionsAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            var shouldImport = await Shell.Current.DisplayAlertAsync(
                "Import inspections",
                "This will replace all current inspections with the contents of the app's inspections.json backup.",
                "Import",
                "Cancel");

            if (!shouldImport)
                return;

            var importedCount = await _backupService.ImportAsync();
            await LoadImportedInspectionsAsync();
            await Shell.Current.DisplayAlertAsync(
                "Import complete",
                $"Imported {importedCount} inspection(s).",
                "OK");
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException or JsonException or
                InvalidDataException or SQLiteException)
        {
            await Shell.Current.DisplayAlertAsync("Import failed", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadImportedInspectionsAsync()
    {
        var inspections = await _repository.GetAllAsync();

        Inspections.Clear();
        foreach (var inspection in inspections)
            Inspections.Add(inspection);

        ApplySearchFilter();
        await RefreshInspectionsAsync();
    }

    public async Task RefreshInspectionsAsync()
    {
        var inspections = await _repository.GetAllAsync();

        TodaysInspections = new ObservableCollection<Inspection>(
            inspections
                .Where(inspection => inspection.ScheduledOn.Date == DateTime.Today)
                .Take(3));

        OnPropertyChanged(nameof(TodaysInspections));
    }

    
}
