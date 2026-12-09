# Dependency Injection Decisions

## 1. Repository Lifetime

`IInspectionRepository` is registered as a Singleton.

Only one repository instance is shared throughout the application. This is suitable for our repository because it manages shared inspection data.

We can switch between `InMemoryInspectionRepository` and `SQLiteInspectionRepository` by changing one registration in `MauiProgram.cs`.

## 2. SQLite Repository Lifetime

`SQLiteInspectionRepository` should be registered as a Singleton.

It maintains a shared `SQLiteAsyncConnection` and a database initialization task. Keeping one instance avoids repeatedly creating connections and initialization tasks.

If it were registered as Transient, every resolution would create a new repository instance and connection. This could cause unnecessary database connections, repeated initialization, and database access coordination problems.

## 3. Page and ViewModel Lifetime

Pages and ViewModels are registered as Transient.

Each time a page or ViewModel is requested from Dependency Injection, a new instance is created. This prevents different page visits from unintentionally sharing old ViewModel state.

## 4. AppShell Lifetime

`AppShell` is registered as a Singleton because it represents the application's shared navigation structure.

## 5. Scoped Lifetime

Scoped lifetime is not currently used.

Unlike ASP.NET Core, a MAUI application does not automatically create a new dependency injection scope for every HTTP request. Our current application does not require manually created scopes.

If a future feature needs a group of services to share one instance during a specific workflow, we can create and dispose an explicit scope for that workflow.

## 6. Repository Implementation Selection

The application currently uses `SQLiteInspectionRepository`.

To switch to the in-memory implementation, we only need to change the `IInspectionRepository` registration in `MauiProgram.cs` to `InMemoryInspectionRepository`.

The ViewModels depend on the interface rather than a concrete repository implementation. Therefore, they do not need to change when the implementation is switched.

## 7. Preferences and Secure Storage

`Preferences` stores the inspection list's selected status filter and the last selected Shell tab. These are non-sensitive display choices, so they can be restored across launches without placing them in the secure credential store.

The current login is a local mock and does not issue a real server authentication token. After the existing credential check succeeds, the application generates a simulated token with an expiry time and stores it in MAUI `SecureStorage`. Startup reads and validates the token before restoring the signed-in route.

A password must never be stored in `Preferences` because preferences are intended for ordinary settings, not secrets. When a real authentication backend is added, it should replace the simulated token with a revocable server-issued token in `SecureStorage`.

## 8. Logging and Exception Handling

The application uses .NET `ILogger` for structured application logging.

The logging minimum level is configured in `MauiProgram.cs`:

- `Debug` is the minimum logging level.
- A custom `FileLoggerProvider` stores log entries locally.
- The Debug logging provider is registered in Debug builds.

The custom `FileLoggerProvider` writes log entries to:

`FileSystem.AppDataDirectory/Logs/app.log`

The log entries include the date and time, log level, logger category, message, and exception details when available.

This allows us to investigate application problems without displaying technical exception details to users.

### Global Exception Handlers

Global exception handlers are registered in `App.xaml.cs`.

Two handlers are used:

- `AppDomain.CurrentDomain.UnhandledException` logs unhandled application exceptions at Critical level.
- `TaskScheduler.UnobservedTaskException` logs unobserved asynchronous task exceptions and marks them as observed.

These handlers provide additional diagnostic information. They do not guarantee recovery from every fatal exception or native platform crash.

### Error Page

We created an `ErrorPage` to provide a friendly user-facing error experience.

The page displays a simple error message and provides a button to return to the Dashboard.

The Error Page is separate from the technical logging system. Users should see understandable messages rather than stack traces or internal exception details.

Navigation to the Error Page has been tested manually. Automatic navigation to this page for every unhandled exception has not yet been implemented or verified.

### Diagnostics Page

We created a `DiagnosticsPage` to help inspect the application's runtime environment.

It displays information such as:

- Application version and build.
- Platform and operating system.
- Network connectivity.
- Database path.
- Log file path.

The page is registered with Shell navigation and can be opened from the testing menu on the Inspection List screen.

This helps developers troubleshoot issues without needing to inspect application internals manually.

## 9. Mock REST API Configuration

### Tool Used

We used json-server to create a mock REST API for inspection data.

The API uses the `db.json` file as its data source and runs on port 3000.

### API Base URLs

- Windows: `http://localhost:3000/`
- Android Emulator: `http://10.0.2.2:3000/`

### Android Emulator Localhost Issue

Initially, we might expect `localhost` to work from the Android Emulator. However, localhost refers to the device itself.

Since the mock REST API is running on the Windows host machine, the Android Emulator cannot access it using `localhost`.

### Solution

We used:

`http://10.0.2.2:3000/`

The address `10.0.2.2` is a special alias provided by the standard Android Emulator. It allows the emulator to access the host computer's loopback interface.

We also started json-server using:

`npx json-server db.json --host 0.0.0.0 --port 3000`

The `--host 0.0.0.0` option allows the server to listen on its network interfaces.

### Android HTTP Configuration

For local development, we enabled cleartext HTTP traffic using:

`android:usesCleartextTraffic="true"`

We also configured Internet permission in AndroidManifest.xml.

For production applications, HTTPS should be used instead.

### API Error Handling and Retry Policy

- GET requests are retried once when temporary failures occur, such as timeouts, network connection failures, or server errors (5xx).
- Client errors (4xx) are not retried because repeating the same request will not fix the problem.
- POST requests are not automatically retried because the server may have successfully created the inspection even if the response was lost. Retrying could create duplicate inspections.
- PUT requests are also not automatically retried because the result of the first update may be uncertain.
- API failures are converted into friendly messages through `ApiException`. Raw exception details must never be displayed to users.