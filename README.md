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
| :--- | :--- | :--- |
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
| :--- | :--- |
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
| :--- | :--- | :--- | :--- | :--- |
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

Use **Export** on the Inspections page to write every stored inspection to
`inspections.json`. **Import** reads that same file and replaces the current
inspection records, preserving their IDs. Import asks for confirmation first.
The file is kept in the app data directory; it is not shown in a file picker
and is not automatically shared with other apps.

The app constructs its path at runtime with
`Path.Combine(FileSystem.AppDataDirectory, "inspections.json")`. The concrete
path is platform- and installation-specific:

| Platform | `FileSystem.AppDataDirectory` | Access |
|---|---|---|
| Android | The app's internal `FilesDir` (typically `/data/user/0/<package>/files`). | Private to this app's sandbox; other apps cannot normally access it. Android's system backup may include it. |
| iOS | The app container's `Library` directory. | Private to this app's sandbox; other apps cannot normally access it. The OS may include it in device backups. |
| Mac Catalyst | The app container's `Library` directory. | Private to this app's container; access is available to this app and system-level backup tools. |
| Windows | The app's `LocalFolder` application-data directory. | Stored in the current user's app data area; available to the app and the OS/user account, not exposed to other apps by this feature. Packaged Windows apps may virtualize the physical path. |

Use the runtime `FileSystem.AppDataDirectory` value rather than hard-coding
these locations. On Apple platforms, the container path can change between
installations or builds. See [Microsoft's .NET MAUI file-system documentation](https://learn.microsoft.com/dotnet/maui/platform-integration/storage/file-system-helpers)
for platform implementation details.

---

## Binding Modes Explained

* **OneWay (`Source → Target`):** Data flows strictly from the ViewModel or Model to the UI. This is used when the interface only needs to display read-only information. For example, an inspection's `Title` comes from the Model and is displayed in a `Label`—the user cannot edit the title directly through that control.
* **TwoWay (`Source ↔ Target`):** Data flows in both directions. This is used when user interaction updates the underlying state, and programmatic state changes must also reflect in the UI. For example, typing in the Search `Entry` updates the ViewModel's `SearchText` property, while clearing or modifying `SearchText` in the ViewModel automatically updates the text displayed in the `Entry`.

---

## Shell Routes and Navigation

The application uses URI-based navigation through `Shell.Current.GoToAsync(...)`. The registered and shell-defined routes are:

| Route | Page | Parameters |
| :--- | :--- | :--- |
| `login` | `LoginPage` | None |
| `//dashboard` | `DashboardPage` | None |
| `//inspections` | `InspectionListPage` | None |
| `//profile` | `InspectorProfilePage` | None |
| `InspectionDetailPage?inspectionId={id}` | `InspectionDetailPage` | `inspectionId`: integer ID of the selected inspection |

`InspectionDetailPage` is registered in `AppShell.xaml.cs` with `Routing.RegisterRoute(...)`. The `InspectionDetailViewModel` receives `inspectionId` through the `QueryProperty` attribute and loads the matching inspection from `InspectionService`.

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
| :--- | :--- |
| **Without protection** (`Command(async () => ...)`) | Both taps can queue execution. The login logic may run twice, and navigation can be triggered multiple times almost simultaneously. |
| **With `AsyncRelayCommand` protection** | First tap starts login and marks command as executing. During execution, `CanExecute` becomes false, so the second tap is ignored. Only one login flow runs and only one navigation attempt is made. |

### What Happens If User Taps Reload Inspections Twice Quickly?

| Scenario | Runtime Result |
| :--- | :--- |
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