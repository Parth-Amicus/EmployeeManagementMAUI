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