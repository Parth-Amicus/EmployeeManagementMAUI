# Architecture and Technical Decisions

This document records the major technical decisions made during the development of EmployeeManagementMAUI, the reasons behind those decisions, and the alternatives considered or rejected.

---

## 1. Application Framework — .NET MAUI 10

**Decision:** Use .NET MAUI 10 as the cross-platform application framework.

**Reason:**
- Supports Android, iOS, MacCatalyst, and Windows.
- Allows shared application logic using C#.
- Provides native platform integration.
- Supports XAML-based user interfaces.

**Alternative rejected:** Developing separate native applications for Android and iOS.

**Why rejected:** Separate applications would duplicate UI and business logic, increasing development and maintenance effort.

## 2. MVVM Architecture

**Decision:** Use the Model-View-ViewModel (MVVM) architectural pattern.

**Reason:**
- Separates user interface code from presentation logic.
- Supports data binding and commands.
- Improves maintainability.
- Makes ViewModels easier to test independently.

**Alternative rejected:** Placing application logic directly inside page code-behind files.

**Why rejected:** This would tightly couple application logic to UI components and make testing and maintenance more difficult.

## 3. Dependency Injection Decisions

### 3.1 Repository Lifetime

`IInspectionRepository` is registered as a Singleton.

Only one repository instance is shared throughout the application. This is suitable for our repository because it manages shared inspection data.

We can switch between `InMemoryInspectionRepository` and `SQLiteInspectionRepository` by changing one registration in `MauiProgram.cs`.

**Alternative considered:** Transient repository registration.

**Why not selected:** The SQLite implementation maintains shared database connection and initialization state. Creating multiple instances would introduce unnecessary database initialization and connection-management complexity.

### 3.2 SQLite Repository Lifetime

`SQLiteInspectionRepository` should be registered as a Singleton.

It maintains a shared `SQLiteAsyncConnection` and a database initialization task. Keeping one instance avoids repeatedly creating connections and initialization tasks.

If it were registered as Transient, every resolution would create a new repository instance and connection. This could cause unnecessary database connections, repeated initialization, and database access coordination problems.

### 3.3 Page and ViewModel Lifetime

Pages and ViewModels are registered as Transient.

Each time a page or ViewModel is requested from Dependency Injection, a new instance is created. This prevents different page visits from unintentionally sharing old ViewModel state.

**Alternative considered:** Singleton pages and ViewModels.

**Why rejected:** Singleton ViewModels could retain stale navigation, selection, and editing state between page visits.

### 3.4 AppShell Lifetime

`AppShell` is registered as a Singleton because it represents the application's shared navigation structure.

**Alternative considered:** Transient AppShell registration.

**Why rejected:** Recreating the application's main navigation structure unnecessarily could complicate navigation state management.

### 3.5 Scoped Lifetime

Scoped lifetime is not currently used.

Unlike ASP.NET Core, a MAUI application does not automatically create a new dependency injection scope for every HTTP request. Our current application does not require manually created scopes.

If a future feature needs a group of services to share one instance during a specific workflow, we can create and dispose an explicit scope for that workflow.

## 4. Repository Implementation Selection

The application currently uses `SQLiteInspectionRepository`.

To switch to the in-memory implementation, we only need to change the `IInspectionRepository` registration in `MauiProgram.cs` to `InMemoryInspectionRepository`.

The ViewModels depend on the interface rather than a concrete repository implementation. Therefore, they do not need to change when the implementation is switched.

**Alternative rejected:** Direct database access from ViewModels.

**Why rejected:** This would mix presentation logic with data-access responsibilities and make testing and maintenance more difficult.

## 5. SQLite for Local Storage

**Decision:** Use SQLite for persistent local application data.

**Reason:**
- Supports offline access.
- Stores inspection records locally.
- Does not require a remote database connection for normal local reads.
- Supports structured data and queries.

The database file is:

`EmployeeManagement.db3`

It is stored in:

`FileSystem.AppDataDirectory`

The repository initializes the Inspection and Note tables.

**Alternative rejected:** Storing all inspection information exclusively on a remote server.

**Why rejected:** The application needs to remain usable when network connectivity is unavailable.

## 6. Offline-First Data Access

**Decision:** Load inspection records from SQLite before refreshing data from the API.

**Reason:**
- Provides faster access to locally available data.
- Allows users to view existing records without waiting for the network.
- Supports offline application usage.

The application follows this general sequence:

1. Load locally stored inspection records.
2. Display available records.
3. Check connectivity.
4. Refresh data from the API when available.
5. Merge API data with local records.

**Alternative rejected:** Waiting for the API response before displaying inspections.

**Why rejected:** This would make the application dependent on network availability and could delay access to locally stored data.

## 7. API DTO Mapping

**Decision:** Keep API DTOs separate from local application models and use `InspectionMappingService`.

**Reason:**
- Separates the server data contract from the local database model.
- Allows local-only fields to exist without being part of the API contract.
- Centralizes mapping logic.

The `InspectionDto` is used for API communication, while `Inspection` represents the local application model.

**Alternative rejected:** Using the same model directly for all API and database operations.

**Why rejected:** Local persistence fields and server fields have different responsibilities.

## 8. Preserve Pending Local Changes During API Merge

**Decision:** Merge API data without overwriting locally pending changes or locally stored photo paths.

**Reason:**
- Prevents remote refreshes from destroying unsynchronized local work.
- Preserves local image references.
- Supports offline-first operation.

The repository uses a merge operation to preserve pending local changes while incorporating API records.

**Alternative rejected:** Replacing the entire local inspection table with every API response.

**Why rejected:** This could overwrite changes that have not yet synchronized and remove local-only information.

## 9. Background Synchronization

**Decision:** Use a dedicated `InspectionSyncService` and connectivity monitoring.

**Reason:**
- Separates synchronization from page presentation.
- Allows synchronization when connectivity changes.
- Keeps synchronization logic reusable.

The application uses connectivity events and synchronization logic to process pending inspection changes.

**Alternative rejected:** Performing all synchronization only when the user manually refreshes the inspection list.

**Why rejected:** Users should not have to remember to manually synchronize pending records.

**Future improvement:** Strengthen retry handling, conflict resolution, duplicate prevention, and synchronization recovery for production use.

## 10. Preferences and Secure Storage

### 10.1 Preferences

`Preferences` stores the inspection list's selected status filter and the last selected Shell tab.

These are non-sensitive display choices, so they can be restored across launches without placing them in the secure credential store.

**Alternative rejected:** Storing every UI setting in SQLite.

**Why rejected:** A relational database is unnecessary for simple key-value application settings.

### 10.2 SecureStorage

The current login is a local mock and does not issue a real server authentication token.

After the existing credential check succeeds, the application generates a simulated token with an expiry time and stores it in MAUI `SecureStorage`.

Startup reads and validates the token before restoring the signed-in route.

A password must never be stored in `Preferences` because preferences are intended for ordinary settings, not secrets.

When a real authentication backend is added, it should replace the simulated token with a revocable server-issued token in `SecureStorage`.

**Alternative rejected:** Storing session information or passwords in plain-text application preferences.

**Why rejected:** Ordinary preferences are not intended for sensitive credential information.

**Limitation:** The current local authentication mechanism is not production-grade authentication. It does not provide server-side identity verification or authorization.

## 11. Logging and Exception Handling

The application uses .NET `ILogger` for structured application logging.

The logging minimum level is configured in `MauiProgram.cs`:

- Debug is the minimum logging level.
- A custom `FileLoggerProvider` stores log entries locally.
- The Debug logging provider is registered in Debug builds.

The custom `FileLoggerProvider` writes log entries to:

`FileSystem.AppDataDirectory/Logs/app.log`

The log entries include:
- Date and time.
- Log level.
- Logger category.
- Message.
- Exception details when available.

This allows us to investigate application problems without displaying technical exception details to users.

### 11.1 Global Exception Handlers

Global exception handlers are registered in `App.xaml.cs`.

Two handlers are used:

- `AppDomain.CurrentDomain.UnhandledException` logs unhandled application exceptions at Critical level.
- `TaskScheduler.UnobservedTaskException` logs unobserved asynchronous task exceptions and marks them as observed.

These handlers provide additional diagnostic information. They do not guarantee recovery from every fatal exception or native platform crash.

### 11.2 Error Page

We created an `ErrorPage` to provide a friendly user-facing error experience.

The page displays a simple error message and provides a button to return to the Dashboard.

The Error Page is separate from the technical logging system. Users should see understandable messages rather than stack traces or internal exception details.

Navigation to the Error Page has been tested manually. Automatic navigation to this page for every unhandled exception has not yet been implemented or verified.

### 11.3 Diagnostics Page

We created a `DiagnosticsPage` to help inspect the application's runtime environment.

It displays information such as:

- Application version and build.
- Platform and operating system.
- Network connectivity.
- Database path.
- Log file path.

The page is registered with Shell navigation and can be opened from the testing menu on the Inspection List screen.

This helps developers troubleshoot issues without needing to inspect application internals manually.

**Alternative rejected:** Relying only on Visual Studio Debug output.

**Why rejected:** Debug output is not sufficient for investigating issues from installed Release builds.

## 12. Mock REST API Configuration

### 12.1 Tool Used

We used json-server to create a mock REST API for inspection data.

The API uses the `db.json` file as its data source and runs on port 3000.

### 12.2 API Base URLs

- Windows: `http://localhost:3000/`
- Android Emulator: `http://10.0.2.2:3000/`

### 12.3 Android Emulator Localhost Issue

Initially, we might expect `localhost` to work from the Android Emulator. However, localhost refers to the device itself.

Since the mock REST API is running on the Windows host machine, the Android Emulator cannot access it using `localhost`.

### 12.4 Solution

We used:

`http://10.0.2.2:3000/`

The address `10.0.2.2` is a special alias provided by the standard Android Emulator. It allows the emulator to access the host computer's loopback interface.

We also started json-server using:

```bash
npx json-server db.json --host 0.0.0.0 --port 3000
```

The `--host 0.0.0.0` option allows the server to listen on its network interfaces.

### 12.5 Android HTTP Configuration

For local development, we enabled cleartext HTTP traffic using:

`android:usesCleartextTraffic="true"`

We also configured Internet permission in `AndroidManifest.xml`.

For production applications, HTTPS should be used instead and cleartext HTTP traffic should be disabled.

**Alternative rejected:** Using the Windows localhost address directly from the Android emulator.

**Why rejected:** The emulator has its own localhost environment and cannot use the host computer's `localhost` address directly.

## 13. API Error Handling and Retry Policy

**Decision:** Use different retry behaviour depending on the HTTP operation and failure type.

The current API handling follows these rules:

- GET requests are retried once when temporary failures occur, such as timeouts, network connection failures, or server errors (5xx).
- Client errors (4xx) are not retried because repeating the same request will not fix the problem.
- POST requests are not automatically retried because the server may have successfully created the inspection even if the response was lost. Retrying could create duplicate inspections.
- PUT requests are also not automatically retried because the result of the first update may be uncertain.
- API failures are converted into friendly messages through `ApiException`. Raw exception details must never be displayed to users.

**Alternative rejected:** Automatically retrying every HTTP request.

**Why rejected:** Retrying non-idempotent operations without knowing whether the original request succeeded could create duplicate or inconsistent records.

## 14. MediaPicker and Local Photo Storage

**Decision:** Use MAUI `MediaPicker` and copy selected or captured photos into application storage.

**Reason:**
- Uses native platform camera and media capabilities.
- Keeps application photo files available after temporary capture files are no longer available.
- Allows inspection records to retain a local photo path.

The `PhotoPath` field stores the local photo reference.

**Alternative rejected:** Keeping only a temporary camera capture path.

**Why rejected:** Temporary files may not remain available for later inspection viewing.

## 15. JSON Backup and Restore

**Decision:** Implement inspection export and import through `InspectionBackupService` using JSON.

The backup file is stored as:

`inspections.json`

in `FileSystem.AppDataDirectory`.

**Reason:**
- Provides a portable backup format.
- Makes data export and import easier to inspect.
- Does not require a remote backup service.

**Alternative rejected:** Depending exclusively on server-side backups.

**Why rejected:** The application also requires a local data backup and restore mechanism.

**Future improvement:** Strengthen backup validation, sensitive data handling, and recovery testing.

## 16. Shell Navigation

**Decision:** Use MAUI Shell for primary navigation and registered routes for detail pages.

The main tab destinations are:

- Dashboard.
- Inspections.
- Profile.

The inspection detail screen is registered as a Shell route. Login is handled separately from the main tab navigation.

**Reason:**
- Provides structured tab-based navigation.
- Supports route-based navigation.
- Integrates with dependency injection and page creation.

**Alternative rejected:** Manually managing every page through navigation stacks.

**Why rejected:** Shell provides a consistent structure for primary application navigation.

## 17. Android Release Signing

**Decision:** Use a dedicated RSA 2048 Android release keystore and an environment variable for the signing password.

Signing configuration:

- Keystore: `C:\AndroidSigning\employee-management-release.jks`
- Alias: `employee-management`
- Algorithm: RSA
- Key size: 2048 bits
- Validity: 10,000 days

**Reason:**
- Produces a signed Android release package.
- Keeps signing credentials outside source code.
- Supports repeatable local release builds.

**Alternative rejected:** Using the default debug signing key for release distribution.

**Why rejected:** Debug signing is not appropriate for a controlled production release process.

The keystore must be backed up securely and must never be committed to Git.

## 18. GitHub Actions

**Decision:** Use GitHub Actions to automate Android Release builds on every push.

Workflow file:

`.github/workflows/android-build.yml`

**Reason:**
- Automates repeatable builds.
- Provides build logs.
- Stores generated APKs as downloadable artifacts.
- Uses GitHub Secrets for signing credentials.

The workflow uses these repository secrets:

- `ANDROID_KEYSTORE_BASE64`
- `ANDROID_KEYSTORE_PASSWORD`
- `ANDROID_KEY_ALIAS`

**Alternative rejected:** Performing every build manually on a developer workstation.

**Why rejected:** Manual-only builds are harder to reproduce and automate.

**Status:** Workflow definition and GitHub Secrets have been prepared. A successful GitHub Actions run is still required before automated CI can be considered verified.

## 19. Android APK for Direct Testing

**Decision:** Generate a signed APK for direct emulator and device installation.

**Reason:**
- Easy to install directly.
- Useful for testing a Release build outside Visual Studio.
- Allows signature verification using Android SDK Build Tools.

The signed APK was successfully verified with `apksigner`, installed, and launched on an Android emulator.

**Alternative considered:** Using only an Android App Bundle for local installation testing.

**Why not selected:** APK is more convenient for direct installation and assignment demonstration.

**Future consideration:** Generate and validate an AAB for Google Play distribution.

## 20. Future Production Decisions

The following decisions remain open because production infrastructure has not yet been implemented:

- Selection of a production backend and database.
- Server-side authentication and authorization provider.
- Production API deployment and HTTPS configuration.
- Synchronization conflict-resolution strategy.
- Production crash reporting and monitoring.
- Google Play and Apple App Store distribution configuration.
- iOS signing and provisioning.

These decisions should be made when the production requirements and infrastructure are defined rather than assumed during mock API development.

---

## Final Summary

The architecture prioritizes separation of concerns, maintainability, local data persistence, offline-first access, and reusable services.

The implementation uses .NET MAUI 10, MVVM, dependency injection, SQLite, a repository pattern, JSON Server for development API integration, and GitHub Actions for automated Android build preparation.

The most important future improvements are production backend integration, secure server-side authentication, stronger synchronization guarantees, automated testing, and store-release validation.