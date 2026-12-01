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

The application currently uses `InMemoryInspectionRepository`.

To switch to SQLite, we only need to change the `IInspectionRepository` registration in `MauiProgram.cs` to `SQLiteInspectionRepository`.

The ViewModels depend on the interface rather than a concrete repository implementation. Therefore, they do not need to change when the implementation is switched.

## 7. Preferences and Secure Storage

`Preferences` stores the inspection list's selected status filter and the last selected Shell tab. These are non-sensitive display choices, so they can be restored across launches without placing them in the secure credential store.

The current login is a local mock and does not issue an authentication token. After the existing credential check succeeds, the email and password are stored in MAUI `SecureStorage`; startup reads and revalidates them before restoring the signed-in route. A password must never be stored in `Preferences` because preferences are intended for ordinary settings, not secrets. When a real authentication backend is added, it should replace the stored password with a revocable token in `SecureStorage`.



## Mock REST API Configuration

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

