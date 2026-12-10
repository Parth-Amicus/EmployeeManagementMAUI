# EmployeeManagementMAUI

A cross-platform employee management application built with .NET MAUI following the **Model-View-ViewModel (MVVM)** architectural pattern.

---

## Project Structure

The project follows an MVVM-oriented folder structure to ensure clean separation of concerns and maintainability:

```text
EmployeeManagementMAUI/
│
├── Models/                 # Application data models
├── ViewModels/             # UI state, properties, and commands
├── Views/                  # XAML pages and their code-behind files
├── Controls/               # Reusable UI components
├── Services/               # Reusable application services
│
├── Resources/              # App assets and styling
│   ├── AppIcon/
│   ├── Fonts/
│   ├── Images/
│   ├── Raw/
│   └── Splash/
│
├── Platforms/              # Platform-specific code and configurations
│   ├── Android/
│   ├── iOS/
│   ├── MacCatalyst/
│   └── Windows/
│
├── App.xaml                # Application-wide resources and styles
├── App.xaml.cs             # Initializes the application and creates its window
├── AppShell.xaml           # Defines the application's navigation structure
├── AppShell.xaml.cs        # Code-behind for AppShell
├── MauiProgram.cs          # Configures the MAUI application, fonts, and services
├── MainPage.xaml           # Main application landing page
├── MainPage.xaml.cs        # Code-behind for MainPage
└── EmployeeManagementMAUI.csproj
```

---

## MVVM Architecture

The application implements the **Model-View-ViewModel (MVVM)** pattern to decouple UI code from business and presentation logic:

* **Model:** Represents the application's core data structures and business entities.
* **View:** Represents the user interface, developed using XAML (`Views/`).
* **ViewModel:** Contains the presentation logic, commands, and UI state (`ViewModels/`).

### How MVVM Works in This App
1. The user interacts with a control in the **View**.
2. The **View** invokes a command or updates a data-bound property.
3. The **ViewModel** processes the interaction and executes necessary business logic.
4. The **ViewModel** updates its observable properties.
5. **Data binding** automatically reflects those changes in the UI.

### Key Entry & Configuration Files
* **`MauiProgram.cs`**: Configures the MAUI application builder, dependency injection, fonts, and services.
* **`App.xaml.cs`**: Initializes the application instance and creates the main application `Window`.
* **`AppShell.xaml`**: Defines the visual hierarchy and URI-based navigation structure of the app.

---

## Application Lifecycle Observation

Below are the observed window lifecycle events during testing and their practical real-world use cases in .NET MAUI:

### Observed Event Flows
1. **Application Launch:** `Created` ➔ `Activated`
2. **Pressing Home (Backgrounding):** `Deactivated` ➔ `Stopped`
3. **Returning to Application:** `Resumed` ➔ `Activated`
4. **Application Termination:** `Stopped` ➔ `Destroying`

### Real-World Lifecycle Use Cases

| Lifecycle Event | Practical Use Case |
| :--- | :--- |
| **`Created`** | Initialize window-specific resources and initial state. |
| **`Activated`** | Refresh important information when the user brings the app into focus. |
| **`Deactivated`** | Pause UI animations, media, or sensitive operations. |
| **`Stopped`** | Save important application state and pause background work. |
| **`Resumed`** | Refresh visible data and restart necessary operations. |
| **`Destroying`** | Release window-specific resources and unsubscribe from events. |

### Safe Area Handling

* **Requirement:** Ensure that application content is not hidden behind device-specific screen areas such as notches, status bars, navigation bars, or home indicators.
* **Why It Is Needed:** Modern smartphones feature diverse screen designs—including notches, camera cutouts, status bars, and home indicators. Without proper safe area handling, UI elements can overlap these system areas, making them difficult to read or interact with.

#### Implementation
* Applied the `SafeAreaEdges` property on `InspectorProfilePage`.
* Set `SafeAreaEdges="All"` to respect all safe area insets, keeping profile content within the visible screen area and accounting for the on-screen software keyboard.
* Wrapped the layout in a `ScrollView` so profile content remains accessible and scrollable on smaller screens.

#### Testing & Verification
* Verified `InspectorProfilePage` on the Android emulator for proper system bar spacing, content visibility, and screen orientation changes.

---

### CollectionView vs. ListView

* **Objective:** Implement the same inspection list using both `CollectionView` and `ListView` to evaluate their architectural and performance differences.

#### Shared Data Setup
Both implementations share the exact same underlying data layer to ensure a direct comparison:
* **Model & ViewModel:** Powered by the shared `Inspection` model and `InspectionListViewModel`.
* **Dataset:** Uses 10 hardcoded inspection records, each containing a **Title**, **Site**, **Status**, and **Scheduled Date**.

#### Implementation Details

| Control | Implementation Highlights |
| :--- | :--- |
| **`CollectionView`** | • Defined item appearance directly via `DataTemplate`.<br>• Enabled single-item selection using `SelectionMode="Single"`.<br>• Styled the active selection state with `VisualStateManager` (light blue background and blue border). |
| **`ListView`** | • Defined row layouts using `DataTemplate` wrapped inside a `ViewCell`.<br>• Enabled dynamic row sizing with `HasUnevenRows="True"`.<br>• Configured single-item selection. |

#### Feature Comparison

| Feature | CollectionView | ListView |
|---|---|---|
| **Item Template** | `DataTemplate` | `DataTemplate` with `ViewCell` |
| **Layout Flexibility** | High (supports linear, grid, and custom layouts) | Limited (vertical lists only) |
| **Virtualization** | Efficient, modern virtualization | Older virtualization implementation |
| **Selection** | Supports `None`, `Single`, and `Multiple` | Supports `None` and `Single` (multi-select requires custom workarounds) |
| **Modern MAUI Choice** | Recommended | Legacy control |

#### Conclusion
* **Primary Choice:** `CollectionView` is the clear choice for scaling to 1,000+ inspection records due to its efficient item virtualization, superior layout flexibility, and modern API.
* **Learning Outcome:** `ListView` was implemented alongside it to understand legacy Xamarin.Forms/MAUI patterns and contrast them with modern best practices.

---

## Data Binding & Collections (`ObservableCollection` vs. `List`)

To keep the UI synchronized with dynamic data changes, the application uses `ObservableCollection<T>` instead of a standard `List<T>` for data-bound collections.

For example, `InspectionListViewModel` stores inspection records in an `ObservableCollection<Inspection>`, which `InspectionListPage` binds to its `CollectionView` via `ItemsSource="{Binding Inspections}"`.

### Experiment & Runtime Behavior

| Collection Type | Runtime Behavior |
|---|---|
| **`ObservableCollection<Inspection>`** | Raises a change notification whenever an inspection is added or removed, causing the `CollectionView` to update automatically. |
| **`List<Inspection>`** | Does not notify the UI when items are added or removed, leaving the `CollectionView` out of sync until manually refreshed. |

### Key Takeaway
* **`ObservableCollection<T>`** implements `INotifyCollectionChanged` and `INotifyPropertyChanged`, making it ideal for dynamic MAUI UI bindings where items are added, removed, or reset at runtime.
* **`List<T>`** lacks change notifications and is best reserved for static data or internal logic where the UI does not need to react to collection modifications without reassigning `ItemsSource`.

## MVVM Responsibilities in EmployeeManagementMAUI

The application follows the Model-View-ViewModel (MVVM) architectural pattern.

| Component | Responsibility | Implementation in this application |
|---|---|---|
| Model | Represents the application's data. Contains properties describing an inspection. | `Inspection.cs` contains Id, Title, SiteName, Status, Priority, ScheduledOn, InspectorName and Notes. |
| View | Represents the user interface. Displays data and provides controls for user interaction. | `InspectionListPage.xaml` displays inspection cards using CollectionView and shows loading progress using ActivityIndicator. |
| ViewModel | Acts as a connection between the Model and View. Holds presentation data, manages operations and notifies the View when properties change. | `InspectionListViewModel.cs` maintains the ObservableCollection, manages IsBusy and loads inspections asynchronously. |

### Simulated Loading

When the InspectionListPage is initialized, the ViewModel starts loading inspections.

1. IsBusy is set to true.
2. Task.Delay(2000) simulates a two-second data-loading operation.
3. Inspection records are added to the ObservableCollection.
4. IsBusy is set to false.
5. The ActivityIndicator stops automatically through data binding.

### Why MVVM?

MVVM separates application logic from the user interface. This makes the application easier to maintain, test and extend. The ViewModel can manage data and operations without directly accessing UI controls.

## Data Binding Reference

| Control | Property | Binding | Mode | Direction |
|---|---|---|---|---|
| **Search Entry** | `Text` | `SearchText` | `TwoWay` | View ↔ ViewModel |
| **CollectionView** | `ItemsSource` | `FilteredInspections` | `OneWay` | ViewModel → View |
| **ActivityIndicator** | `IsRunning` | `IsBusy` | `OneWay` | ViewModel → View |
| **ActivityIndicator** | `IsVisible` | `IsBusy` | `OneWay` | ViewModel → View |
| **Title Label** | `Text` | `Title` | `OneWay` | Model → View |
| **Site Name Label** | `Text` | `SiteName` | `OneWay` | Model → View |
| **StatusBadge** | `Status` | `Status` | `OneWay` | Model → View |
| **StatusBadge** | `Priority` | `Priority` | `OneWay` | Model → View |

---

## Inspection JSON Backup

Use **Export** on the Inspections page to write every stored inspection to `inspections.json`. **Import** reads that same file and replaces the current inspection records, preserving their IDs. Import asks for confirmation first.

The file is kept in the app data directory; it is not shown in a file picker and is not automatically shared with other apps.

The app constructs its path at runtime with:

```csharp
Path.Combine(FileSystem.AppDataDirectory, "inspections.json")
```

The concrete path is platform- and installation-specific:

| Platform | `FileSystem.AppDataDirectory` | Access |
|---|---|---|
| Android | The app's internal `FilesDir` (typically `/data/user/0/<package>/files`). | Private to this app's sandbox; other apps cannot normally access it. Android's system backup may include it. |
| iOS | The app container's `Library` directory. | Private to this app's sandbox; other apps cannot normally access it. The OS may include it in device backups. |
| Mac Catalyst | The app container's `Library` directory. | Private to this app's container; access is available to this app and system-level backup tools. |
| Windows | The app's `LocalFolder` application-data directory. | Stored in the current user's app data area; available to the app and the OS/user account, not exposed to other apps by this feature. Packaged Windows apps may virtualize the physical path. |

Use the runtime `FileSystem.AppDataDirectory` value rather than hard-coding these locations. On Apple platforms, the container path can change between installations or builds. See [Microsoft's .NET MAUI file-system documentation](https://learn.microsoft.com/dotnet/maui/platform-integration/storage/file-system-helpers) for platform implementation details.

---

## Binding Modes Explained

* **OneWay (`Source → Target`):** Data flows strictly from the ViewModel or Model to the UI. This is used when the interface only needs to display read-only information. For example, an inspection's `Title` comes from the Model and is displayed in a `Label`—the user cannot edit the title directly through that control.
* **TwoWay (`Source ↔ Target`):** Data flows in both directions. This is used when user interaction updates the underlying state, and programmatic state changes must also reflect in the UI. For example, typing in the Search `Entry` updates the ViewModel's `SearchText` property, while clearing or modifying `SearchText` in the ViewModel automatically updates the text displayed in the `Entry`.

---

## Shell Routes and Navigation

The application uses URI-based navigation through `Shell.Current.GoToAsync(...)`. The registered and shell-defined routes are:

| Route | Page | Parameters |
|---|---|---|
| `login` | `LoginPage` | None |
| `//dashboard` | `DashboardPage` | None |
| `//inspections` | `InspectionListPage` | None |
| `//profile` | `InspectorProfilePage` | None |
| `InspectionDetailPage?inspectionId={id}` | `InspectionDetailPage` | `inspectionId`: integer ID of the selected inspection |

`InspectionDetailPage` is registered in `AppShell.xaml.cs` with `Routing.RegisterRoute(...)`. The `InspectionDetailViewModel` receives `inspectionId` through navigation query handling and loads the matching inspection from the repository.

### Why Shell Routes Were Used

Shell routes give the app one consistent navigation mechanism and expose each destination through a route URI. This is useful for application-wide tabs, absolute navigation with `//`, route parameters, and future deep-linking or navigation invoked outside a page's code-behind.

The `//dashboard`, `//inspections`, and `//profile` routes switch directly between the shell's main tab destinations. The detail route is relative and pushes `InspectionDetailPage` onto the navigation stack, allowing the platform back button or the shell back navigation to return to the previous page.

### When `PushAsync` Would Be a Better Choice

`Navigation.PushAsync(...)` would be more appropriate for a small, isolated page hierarchy that does not need shell route registration or global URI addressing. It is also a good fit for tightly coupled content in a navigation page, especially when navigation is local and the destination should not be reachable as an application-level route.

Push-style navigation can be useful for a short, temporary sub-flow, but it does not provide the same centralized shell route/deep-link structure that this app uses. This application therefore uses Shell routes for its main destinations and parameterized detail navigation, while keeping direct push navigation as a reasonable alternative for local, one-off page sequences.

## Command Re-Entry Protection (Double-Tap Behavior)

The app now uses custom command types:

* `RelayCommand` for synchronous actions with `CanExecute`.
* `AsyncRelayCommand` for asynchronous actions with both `CanExecute` and in-flight execution guarding.

`LoginViewModel` and `InspectionListViewModel` both use `AsyncRelayCommand` so a second tap while the first execution is still running is ignored.

### What Happens If User Taps Login Twice Quickly?

| Scenario | Runtime Result |
|---|---|
| **Without protection** (`Command(async () => ...)`) | Both taps can queue execution. The login logic may run twice, and navigation can be triggered multiple times almost simultaneously. |
| **With `AsyncRelayCommand` protection** | First tap starts login and marks command as executing. During execution, `CanExecute` becomes false, so the second tap is ignored. Only one login flow runs and only one navigation attempt is made. |

### What Happens If User Taps Reload Inspections Twice Quickly?

| Scenario | Runtime Result |
|---|---|
| **Without protection** | Two load operations can start close together, causing duplicate work and possible duplicate list entries if both add data. |
| **With `AsyncRelayCommand` protection** | First tap starts loading. While loading, command `CanExecute` is false. Additional taps are ignored until loading completes. |

# Assignment 4

## 1. Inspection Photograph Permissions (Task 3)

The application allows users to capture new photographs using the device camera or select existing images via the system photo picker.

### Android Configuration
* **Manifest Declaration:** Camera access is declared in `Platforms/Android/AndroidManifest.xml` using `android.permission.CAMERA`.
* **Runtime Permissions:** Camera permission is requested dynamically at runtime when the user accesses the camera feature.
* **Photo Picker:** Uses the modern Android photo picker via .NET MAUI's `MediaPicker`, eliminating the need for broad external storage permissions.
* **Graceful Fallback:** If a user denies permission, the app catches `PermissionException`, displays a user-friendly alert, and allows the user to continue saving the inspection without a photo.

### iOS Configuration
* **Usage Descriptions:** Permission prompts are configured in `Platforms/iOS/Info.plist`:
  * `NSCameraUsageDescription` explains why camera access is needed.
  * `NSPhotoLibraryUsageDescription` explains why photo library access is needed.
* **System Prompts:** iOS automatically displays permission dialogs when the camera or photo library is accessed for the first time.
* **Graceful Fallback:** Denied permissions are caught via `PermissionException`, showing a clear error message while letting the user complete the inspection without an image.

### Shared .NET MAUI Implementation
* **Unified Media API:** Both platforms rely on `MediaPicker.Default.CapturePhotoAsync()` and `MediaPicker.Default.PickPhotoAsync()`.
* **Local Storage:** Selected or captured images are copied into the application's private data directory (`FileSystem.AppDataDirectory`).
* **Database Efficiency:** Only the local file path string is persisted in the SQLite database rather than storing raw binary blobs.
* **Resilience:** All media operations are wrapped in exception handling to gracefully manage unsupported hardware, denied permissions, or cancelled actions without crashing.

---

## 2. Haptic Feedback (Task 4)

The application provides tactile confirmation to the user immediately after an inspection is successfully saved.

### Android Configuration
* **Manifest Declaration:** Vibration support is enabled in `Platforms/Android/AndroidManifest.xml` via `android.permission.VIBRATE`.
* **Hardware Dependency:** Execution relies on the device's vibration motor and system haptic settings. *(Note: Physical feedback may not be noticeable on certain emulators).*

### iOS Configuration
* **System Haptics:** Utilizes iOS's native Taptic Engine / haptic capabilities.
* **Hardware Dependency:** Feedback behavior is governed by device hardware support and user accessibility/system settings.

### Shared .NET MAUI Implementation
* **Cross-Platform API:** Triggers feedback using a single shared call:
  ```csharp
  HapticFeedback.Default.Perform(HapticFeedbackType.Click);
  ```
* **Execution Timing:** Haptic feedback fires strictly **after** the inspection record has been successfully committed to the database.
* **Safe Degradation:** Wrapped in a `try-catch` block so that devices lacking haptic hardware or throwing `FeatureNotSupportedException` do not interrupt the save workflow.

---

# Current Application Implementation

This section documents the additional functionality implemented as the application evolved beyond the original MVVM and UI exercises.

## 1. Offline-First Data Architecture

The application uses SQLite as its local data store and a remote HTTP API as the server data source.

The offline-first approach allows users to access locally stored inspection records even when the device has no internet connection.

### Data Flow

1. The application loads inspection records from the local SQLite database.
2. The UI displays the locally available records without waiting for the network.
3. A background refresh attempts to retrieve the latest records from the API.
4. API records are mapped to application models.
5. The repository merges remote records into SQLite.
6. Local records with pending changes are protected from being overwritten by server data.

### Why SQLite Is Used

SQLite provides a lightweight relational database that runs locally on the device. It does not require a separate database server for local storage.

The database is created in:

```csharp
FileSystem.AppDataDirectory
```

The current database filename is:

```text
EmployeeManagement.db3
```

The SQLite repository initializes the database and creates the required tables for inspections and notes.

### Inspection Synchronization Properties

The `Inspection` model includes synchronization-related properties:

| Property | Purpose |
|---|---|
| `Id` | Local SQLite primary key. |
| `ApiId` | Identifier associated with the remote API record. |
| `PendingSync` | Indicates whether local changes still need to be synchronized. |
| `PhotoPath` | Stores the local path to an inspection photograph. |

The repository uses the local ID for SQLite operations and the API ID to associate records with the remote service.

### Preserving Local Changes

When remote data is merged into SQLite, records marked as pending synchronization are not overwritten by the API response. The merge also preserves the locally stored photograph path.

This prevents a background refresh from unintentionally replacing unsynchronized local work or removing a local photo reference.

## 2. Repository Pattern

The application uses an inspection repository abstraction to separate data access from the ViewModels.

The main repository registration is:

```csharp
builder.Services.AddSingleton<IInspectionRepository, SQLiteInspectionRepository>();
```

The `IInspectionRepository` abstraction allows the application to use different data implementations without changing the ViewModels that depend on it.

| Component | Responsibility |
|---|---|
| `IInspectionRepository` | Defines the inspection data operations. |
| `SQLiteInspectionRepository` | Performs persistent local database operations. |
| `InMemoryInspectionRepository` | Provides an in-memory implementation that can be useful for isolated testing. |

The SQLite repository is registered as a singleton so the application uses a shared repository and database initialization lifecycle rather than creating independent repository instances that could compete for database access.

## 3. Remote API Integration

The application communicates with a mock REST API using `HttpClient`.

The API service is registered using the .NET dependency injection HTTP client factory:

```csharp
builder.Services.AddHttpClient<IApiService, ApiService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
});
```

### API Configuration

The API base address depends on the target platform:

| Environment | Base address |
|---|---|
| Android emulator | `http://10.0.2.2:3000/` |
| Windows or other local development target | `http://localhost:3000/` |

The Android emulator uses `10.0.2.2` to reach the development machine's localhost.

The mock API can be started from the folder containing `db.json` using:

```bash
npx json-server db.json --host 0.0.0.0 --port 3000
```

The `0.0.0.0` host setting allows the development server to accept connections from outside the local loopback interface, including the Android emulator.

**Development note:** The current mock API uses HTTP for local development. Cleartext HTTP should not be treated as a production transport configuration. A production API should use HTTPS.

### DTO Mapping

The application separates API data-transfer objects from its internal application model.

`InspectionDto` represents the API-facing data structure. `InspectionMappingService` maps between `InspectionDto` and `Inspection`.

This separation prevents the application model from being tightly coupled to the exact structure of the remote API.

### API Error Handling and Retry Policy

The API service uses a defined error-handling approach:

* GET requests can be retried once for network failures, timeouts, and server-side 5xx responses.
* Client-side 4xx responses are not automatically retried.
* POST and PUT requests are not automatically retried because the first request may have reached the server even if the client did not receive its response.
* API failures are represented using `ApiException` and handled to provide understandable feedback to the application.

This avoids blindly repeating operations that could create duplicate records or produce uncertain server-side results.

## 4. Background Synchronization

`InspectionSyncService` coordinates synchronization between local SQLite data and the remote API.

The service is registered as a transient dependency:

```csharp
builder.Services.AddTransient<InspectionSyncService>();
```

The application also uses `ConnectivityService` to observe network availability.

The synchronization process is designed to:

1. Identify locally stored records that need synchronization.
2. Send pending local changes to the API when connectivity is available.
3. Update synchronization state after successful operations.
4. Refresh remote records and merge them into the local database.
5. Preserve local pending changes during remote merges.

The application uses connectivity-change notifications to trigger synchronization when the network becomes available.

**Important:** The mock API is a development service. A production deployment would require a reliable hosted backend, authentication, and a more comprehensive synchronization strategy.

## 5. Local Authentication

The application currently implements local, simulated authentication rather than a real server-based authentication system.

`IAuthenticationService` is responsible for the local sign-in and sign-out flow.

### Session Handling

* The application checks for a previously saved session during startup.
* Session information is stored using .NET MAUI `SecureStorage`.
* The saved session is checked before restoring the signed-in application route.
* The login page can restore the previously saved email address.
* The logout action clears the stored session and returns the user to the login flow.

The current token is simulated locally. It is not issued or validated by a real identity provider or authentication API.

**Production consideration:** A real deployment should use a trusted identity provider or backend authentication service, server-issued tokens, secure token refresh, and appropriate authorization checks.

## 6. Dependency Injection

The application configures services and pages in `MauiProgram.cs`.

Dependency injection allows classes to receive the services they require instead of constructing those dependencies themselves.

The current registrations include:

| Service or component | Lifetime | Purpose |
|---|---|---|
| `IInspectionRepository` / `SQLiteInspectionRepository` | Singleton | Shared local inspection data access. |
| `InspectionBackupService` | Singleton | Inspection JSON export and import. |
| `IAuthenticationService` | Singleton | Local authentication and session handling. |
| `ConnectivityService` | Singleton | Network connectivity observation. |
| `InspectionSyncService` | Transient | Synchronization operations. |
| `InspectionMappingService` | Singleton | DTO and model mapping. |
| `IApiService` / `ApiService` | HTTP client registration | Remote API communication. |
| `AppShell` | Singleton | Main application navigation structure. |
| Pages and ViewModels | Transient | Separate page and presentation instances. |

The application uses singleton and transient lifetimes according to the responsibilities and expected usage of each dependency. It does not use scoped lifetimes for its MAUI page and service registrations.

## 7. Inspection Notes

The application supports notes associated with inspection records.

Notes are stored in a separate SQLite table rather than being held only in the page's temporary UI state.

This allows notes to remain available after the application is closed and reopened.

The inspection detail workflow provides the interface for viewing and managing the associated notes.

## 8. Logging and Diagnostics

The application includes logging and diagnostic functionality to help investigate issues during development and testing.

### Application Logging

The application uses .NET logging through `ILogger<T>`.

A custom `FileLoggerProvider` writes application log messages to:

```csharp
Path.Combine(FileSystem.AppDataDirectory, "Logs", "app.log")
```

The application also logs startup information and important diagnostic events.

### Global Exception Handling

The application registers handlers for:

* `AppDomain.CurrentDomain.UnhandledException`
* `TaskScheduler.UnobservedTaskException`

These handlers record unexpected exceptions for diagnostic purposes.

The unobserved task exception handler marks the exception as observed after logging it.

**Limitation:** Logging an unhandled exception does not guarantee that the application can recover safely. The handlers are diagnostic safeguards, not a replacement for handling expected failures within individual operations.

### Diagnostics Page

The Diagnostics page displays useful application and environment information, including:

* Application and build information.
* Platform and operating-system information.
* Network connectivity status.
* SQLite database path.
* Application log path.

The page is intended to make development and troubleshooting easier without requiring the user to locate internal application files manually.

## 9. Performance Observations

The application uses timing measurements to observe the performance of selected operations.

The following values are development observations from the tested environment, not guaranteed performance benchmarks:

| Operation | Observed time |
|---|---:|
| SQLite load | Approximately 41 ms |
| Search | Approximately 38 ms |
| Local refresh | Approximately 73 ms |
| API refresh after merge optimization | Approximately 1,238 ms |

An earlier merge measurement involving approximately 599 records improved from about 599 ms to about 139 ms after optimization.

These measurements were collected using elapsed-time instrumentation such as `Stopwatch`. They are not results from a dedicated profiling or benchmarking suite.

Performance can vary depending on device hardware, database size, API response time, and network conditions.

## 10. Android Release Build

The Android application can be published as a Release APK using the .NET CLI.

From the project directory, run:

```powershell
dotnet publish .\EmployeeManagementMAUI.csproj -f net10.0-android -c Release -p:AndroidPackageFormat=apk
```

The command above illustrates the Release APK build configuration without including signing credentials.

### Signed Release APK

The project has also been configured for signed Android Release builds using a private Android keystore.

The signing keystore is stored outside the source repository. Passwords are supplied through environment variables rather than being written directly into the project file or committed to source control.

The signed APK is generated in:

```text
bin\Release\net10.0-android\publish\
```

The generated signed APK can be verified using Android's `apksigner` tool:

```powershell
& "C:\Program Files (x86)\Android\android-sdk\build-tools\36.0.0\apksigner.bat" verify --verbose --print-certs ".\bin\Release\net10.0-android\publish\com.companyname.employeemanagementmaui-Signed.apk"
```

A successful verification confirms that the APK signature can be validated. It does not by itself establish that the application has passed all release-readiness or store-submission requirements.

### Installing the APK on an Android Emulator

If `adb` is not available in the terminal PATH, use its full SDK path:

```powershell
& "C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe" devices
```

Install the APK:

```powershell
& "C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe" install -r ".\bin\Release\net10.0-android\publish\com.companyname.employeemanagementmaui-Signed.apk"
```

Launch the application:

```powershell
& "C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe" shell monkey -p com.companyname.employeemanagementmaui 1
```

### Signing Security

* Do not commit the `.jks` keystore file to Git.
* Do not commit signing passwords.
* Keep a secure backup of the keystore and its credentials.
* Losing the keystore can prevent future updates from being signed with the same signing identity.
* Use protected repository secrets for automated signing.

## 11. GitHub Actions — Automated Android Build

The repository includes a GitHub Actions workflow at:

```text
.github/workflows/android-build.yml
```

The workflow is configured to run on every push to the repository.

It builds the Android application in Release mode, signs the APK using repository secrets, and uploads the generated APK as a workflow artifact.

### Workflow Steps Explained

1. **Checkout repository**

   Uses `actions/checkout@v4` to download the repository source code into the GitHub Actions runner.

2. **Setup .NET**

   Uses `actions/setup-dotnet@v4` to install the .NET 10 SDK required by the MAUI project.

3. **Setup Java**

   Uses `actions/setup-java@v4` to configure Java 21, which is required by the Android build toolchain.

4. **Setup Android SDK**

   Uses `android-actions/setup-android@v3` to configure the Android SDK on the runner.

5. **Install MAUI Android workload**

   Runs:

   ```bash
   dotnet workload install maui-android
   ```

   This installs the MAUI Android workload required to compile the Android target.

6. **Prepare Android signing keystore**

   Reads the Base64-encoded keystore from a GitHub repository secret and decodes it into a temporary file on the runner.

   The keystore is not stored in the repository.

7. **Publish signed Android APK**

   Runs `dotnet publish` with the Android target framework and Release configuration. Signing values are supplied through GitHub repository secrets.

8. **Upload signed APK**

   Uses `actions/upload-artifact@v4` to upload the generated signed APK so it can be downloaded from the completed workflow run.

### Required GitHub Repository Secrets

The workflow expects the following repository secrets:

| Secret | Purpose |
|---|---|
| `ANDROID_KEYSTORE_BASE64` | Base64-encoded contents of the Android signing keystore. |
| `ANDROID_KEYSTORE_PASSWORD` | Password used for the keystore and signing key in the current configuration. |
| `ANDROID_KEY_ALIAS` | Alias identifying the signing key inside the keystore. |

Secrets should be configured through the repository's **Settings → Secrets and variables → Actions** page.

Never place the actual keystore, password, or Base64-encoded keystore content directly in the workflow file.

### Downloading the Build Artifact

After a successful workflow run:

1. Open the repository on GitHub.
2. Select the **Actions** tab.
3. Open the latest Android Release Build run.
4. Locate the **Artifacts** section.
5. Download `EmployeeManagementMAUI-Android-Release`.

The downloaded artifact contains the signed APK produced by the workflow.

**Verification status:** The workflow file and required repository secrets have been configured. The first pushed workflow run and successful artifact upload still need to be confirmed before treating automated builds as verified.

---

## 12. Testing Status and Known Limitations

The application has been exercised on an Android emulator, including inspection navigation and the main inspection workflows.

### Tested Areas

* Application launch and login flow.
* Inspection list display.
* Inspection search and status filtering.
* Inspection detail navigation.
* Switching between the main Shell tabs.
* Creating and editing inspections.
* Adding and retaining notes after restarting the application.
* Capturing or selecting inspection photographs and retaining their local paths.
* Android Release APK installation and launch.
* APK signature verification.

### Areas Requiring Further Verification

* Full offline operation followed by synchronization after connectivity is restored should be tested as a complete repeatable scenario.
* Automated unit-test coverage is not yet complete.
* The GitHub Actions workflow requires a successful pushed run and artifact download to confirm end-to-end CI operation.
* iOS signing, archive creation, and device testing require a Mac with Xcode and the appropriate Apple Developer signing configuration.
* Production deployment requires a real backend and authentication provider instead of the current mock API and local simulated authentication.

### Current Development Limitations

The application is a learning and development project. The mock JSON Server backend is intended for local testing, not production use.

Before production deployment, the application would need additional work in areas such as backend security, authentication, authorization, synchronization conflict handling, automated testing, release configuration, and platform-specific verification.

---

## 13. Related Project Documentation

The repository contains additional documentation describing the application's implementation and development decisions:

| File | Purpose |
|---|---|
| `README.md` | Project overview, architecture concepts, features, and development notes. |
| `ARCHITECTURE.md` | Application layers, dependencies, and data flow. |
| `DECISIONS.md` | Technical decisions and reasons behind the chosen implementation. |
| `BUILD.md` | Local build, signing, APK verification, and GitHub Actions instructions. |
| `SELF-AUDIT.md` | Current implementation review, known limitations, and improvement areas. |

---

## Conclusion

EmployeeManagementMAUI demonstrates the development of a cross-platform application using .NET MAUI and MVVM.

The project covers XAML-based UI development, data binding, observable collections, Shell navigation, dependency injection, local SQLite persistence, offline-first data handling, remote API integration, synchronization, media handling, haptic feedback, logging, diagnostics, Android signing, and automated build configuration.

The application has evolved from an initial inspection-list exercise into a more complete employee inspection management application, while retaining the original learning notes and implementation comparisons documented above.