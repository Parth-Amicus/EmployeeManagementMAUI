# Application Architecture

## 1. Overview

EmployeeManagementMAUI is a .NET MAUI 10 application that follows the Model-View-ViewModel (MVVM) pattern.

The application separates user interface code, presentation logic, business services, and data persistence.

Its data architecture follows an offline-first approach:

1. Read locally stored data from SQLite.
2. Display local records without waiting for the network.
3. Refresh data from the API when connectivity is available.
4. Merge API records with local records.
5. Preserve locally pending changes.
6. Synchronize pending changes when connectivity returns.

## 2. Architectural Layers

### 2.1 Presentation Layer — Views

The presentation layer contains XAML pages and their code-behind files.

Known application pages include:

- `LoginPage`
- `DashboardPage`
- `InspectionListPage`
- `NewInspectionPage`
- `InspectionDetailPage`
- `InspectorProfilePage`
- `DiagnosticPage`
- `ErrorPage`

Responsibilities:

- Display information to users.
- Collect user input.
- Bind controls to ViewModel properties.
- Display loading, error, and empty states.
- Handle UI-specific events where event arguments or platform interaction are required.

Views should avoid containing database or API business logic.

### 2.2 Presentation Logic Layer — ViewModels

ViewModels connect the user interface to application services.

Known ViewModels include:

- `LoginViewModel`
- `DashboardViewModel`
- `InspectionListViewModel`
- `NewInspectionViewModel`
- `InspectionDetailViewModel`
- `InspectorProfileViewModel`

Responsibilities:

- Expose observable properties.
- Provide commands for user actions.
- Validate user input.
- Call services and repositories.
- Manage loading and error states.
- Update the UI through data binding.

### 2.3 Model Layer

Models represent application data.

Important models include:

- `Inspection`
- `Note`
- `InspectionDto`

The `Inspection` model contains local inspection information and synchronization-related fields, including:

- Local database ID.
- API ID.
- Pending synchronization status.
- Photo path.

The `Note` model stores inspection-related notes.

The DTO represents the API data contract and is separated from the local persistence model.

### 2.4 Repository Layer

The repository layer manages local data access.

Important repository components:

- `IInspectionRepository`
- `SQLiteInspectionRepository`
- `InMemoryInspectionRepository`

`SQLiteInspectionRepository` handles persistent local storage.

Its responsibilities include:

- Database initialization.
- Inspection CRUD operations.
- Note persistence.
- Merging API data with local records.
- Preserving pending local changes.
- Maintaining locally stored photo paths during API merges.

`InMemoryInspectionRepository` provides an alternative in-memory implementation, useful for isolated testing.

### 2.5 Service Layer

Services contain reusable application operations.

| Service | Responsibility |
|---|---|
| `IApiService` / `ApiService` | HTTP communication with the mock REST API |
| `IAuthenticationService` | Local authentication and session management |
| `ConnectivityService` | Monitoring network connectivity |
| `InspectionSyncService` | Synchronizing pending inspection changes |
| `InspectionMappingService` | Mapping between models and API DTOs |
| `InspectionBackupService` | JSON inspection export and import |
| `FileLoggerProvider` | File-based application logging |

The services are registered through dependency injection in `MauiProgram`.

### 2.6 Local Data Layer

SQLite is used for persistent local application data.

Database file:

```text
EmployeeManagement.db3
```

Location:

`FileSystem.AppDataDirectory`

The database contains inspection and note data.

The repository initializes the database and manages access to its tables.

### 2.7 Remote Data Layer

The remote data layer is represented by the development JSON Server API.

Development addresses:

| Platform | API Base URL |
|---|---|
| Android emulator | `http://10.0.2.2:3000/` |
| Other local targets | `http://localhost:3000/` |

The remote API is currently a development mock and must be replaced with a deployed backend before production use.

## 3. Folder Organization

The following is a logical representation of the application structure. Confirm exact physical paths against the repository before treating this as a complete file inventory.

```text
EmployeeManagementMAUI/
│
├── Models/
│   ├── Inspection.cs
│   ├── Note.cs
│   └── InspectionDto.cs
│
├── Views/
│   ├── LoginPage.xaml
│   ├── DashboardPage.xaml
│   ├── InspectionListPage.xaml
│   ├── NewInspectionPage.xaml
│   ├── InspectionDetailPage.xaml
│   ├── InspectorProfilePage.xaml
│   ├── DiagnosticPage.xaml
│   └── ErrorPage.xaml
│
├── ViewModels/
│   ├── LoginViewModel.cs
│   ├── DashboardViewModel.cs
│   ├── InspectionListViewModel.cs
│   ├── NewInspectionViewModel.cs
│   ├── InspectionDetailViewModel.cs
│   └── InspectorProfileViewModel.cs
│
├── Services/
│   ├── ApiService.cs
│   ├── AuthenticationService.cs
│   ├── ConnectivityService.cs
│   ├── InspectionSyncService.cs
│   ├── InspectionMappingService.cs
│   ├── InspectionBackupService.cs
│   └── FileLoggerProvider.cs
│
├── Repositories/
│   ├── IInspectionRepository.cs
│   ├── SQLiteInspectionRepository.cs
│   └── InMemoryInspectionRepository.cs
│
├── Resources/
│   ├── Fonts/
│   ├── Images/
│   ├── Styles/
│   └── AppIcon/
│
├── Platforms/
│   ├── Android/
│   ├── iOS/
│   ├── MacCatalyst/
│   └── Windows/
│
├── .github/
│   └── workflows/
│       └── android-build.yml
│
├── MauiProgram.cs
├── App.xaml
├── AppShell.xaml
├── EmployeeManagementMAUI.csproj
├── BUILD.md
├── README.md
├── ARCHITECTURE.md
├── DECISIONS.md
└── SELF-AUDIT.md
```

## 4. Dependency Injection

Application dependencies are registered in `MauiProgram.cs`.

The current registration approach includes:

- SQLite inspection repository as a singleton.
- Authentication service as a singleton.
- Inspection backup service as a singleton.
- Connectivity service as a singleton.
- Inspection mapping service as a singleton.
- Inspection synchronization service as transient.
- HTTP API service through `AddHttpClient`.
- Application pages and ViewModels as transient.
- AppShell as a singleton.

The SQLite repository is kept as a singleton to avoid multiple repository instances creating competing database initialization tasks or connections.

## 5. Data Flow

### 5.1 Loading the Inspection List

```text
User opens Inspection List
          |
          v
InspectionListPage
          |
          v
InspectionListViewModel
          |
          v
IInspectionRepository
          |
          v
SQLiteInspectionRepository
          |
          v
SQLite Database
          |
          v
Local inspections displayed
```

The application loads locally stored records first, allowing the user to access existing data without waiting for the API.

### 5.2 API Refresh and Merge

```text
InspectionListViewModel
          |
          v
InspectionSync / Refresh Logic
          |
          v
IApiService
          |
          v
Development JSON Server
          |
          v
Inspection DTOs
          |
          v
InspectionMappingService
          |
          v
SQLiteInspectionRepository
          |
          v
Merge API records with local data
          |
          v
Updated inspection list
```

The merge process preserves pending local changes and local photo paths rather than blindly replacing local records with server data.

### 5.3 Offline Inspection Creation

```text
User creates inspection
          |
          v
NewInspectionViewModel
          |
          v
SQLiteInspectionRepository
          |
          v
Save inspection locally
          |
          v
Mark record PendingSync
          |
          v
Wait for connectivity
          |
          v
InspectionSyncService
          |
          v
API synchronization
          |
          v
Update API ID and sync status
```

This flow describes the intended offline-first synchronization process. Final conflict handling and production server guarantees still require further validation.

### 5.4 Inspection Notes

```text
InspectionDetailPage
          |
          v
InspectionDetailViewModel
          |
          v
SQLiteInspectionRepository
          |
          v
Note table
          |
          v
Notes displayed for inspection
```

Notes are stored locally and remain available after application restart.

### 5.5 Photo Capture

```text
User selects photo capture
          |
          v
MediaPicker
          |
          v
Platform permission handling
          |
          v
Capture/select photo
          |
          v
Copy photo into application storage
          |
          v
Save PhotoPath in Inspection
          |
          v
Display photo from local storage
```

### 5.6 Authentication

```text
User enters login details
          |
          v
LoginViewModel
          |
          v
IAuthenticationService
          |
          v
Local credential validation
          |
          v
SecureStorage session information
          |
          v
AppShell navigation
```

Authentication is currently local and hardcoded. It is not a production server-side identity implementation.

## 6. Navigation

The application uses Shell navigation.

The primary tab destinations are:

- Dashboard
- Inspections
- Profile

The inspection detail screen is registered as a Shell route.

Login is handled separately from the main tab navigation.

## 7. Error Handling and Diagnostics

The application includes:

- Global exception handlers.
- Application startup logging.
- File-based logging.
- Diagnostic page.
- Error page.

These facilities help capture application errors and investigate runtime problems. A complete production crash-reporting and recovery strategy remains future work.

## 8. Design Principles

- Separation of concerns.
- Dependency injection.
- MVVM data binding.
- Offline-first data access.
- Local persistence.
- Reusable application services.
- Explicit API-to-model mapping.
- Secure handling of local session information.
- Platform-specific permission handling.

