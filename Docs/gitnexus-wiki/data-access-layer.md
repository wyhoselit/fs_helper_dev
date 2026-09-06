# Data Access Layer

# Data Access Layer (DAL)

Module manages Entity Framework (EF) `DbContext` lifecycles, connection string generation, and ambient transaction scoping.

## Core Components

### 1. Connection Management
*   **`DbSetting`**: POCO for database credentials.
*   **`ConnectionExtensions`**: Extension methods for `DbSetting` to generate `SqlConnection`, `EntityConnectionString`, and runtime `DbContext` connection switching.
*   **`MultipleDbConfiguration`**: `DbConfiguration` implementation for multi-provider support (SQL Server, MySQL, SQLite).

### 2. Ambient Scoping (`DbContextScope`)
Implements "Unit of Work" pattern via ambient context. Ensures single `DbContext` instance per logical flow (async-safe).

*   **`IDbContextScopeFactory`**: Entry point. Creates scopes (`Create`, `CreateReadOnly`, `CreateWithTransaction`).
*   **`DbContextScope`**: Manages `DbContextCollection`. Handles `Commit`/`Rollback` and ambient context registration.
*   **`IAmbientDbContextLocator`**: Allows repositories to resolve the current `DbContext` without direct scope dependency.
*   **`AmbientContextSuppressor`**: `IDisposable` to hide ambient scope during parallel tasks (prevents cross-thread `DbContext` access).

### 3. Repository Base
*   **`RepositoryBase<C>`**: Generic base class for repositories. Wraps `DbContext` lifecycle. Provides standard CRUD and `ExecuteStoreCommand`.

## Architecture Flow

```mermaid
graph TD
    Factory[IDbContextScopeFactory] --> Scope[DbContextScope]
    Scope --> Collection[DbContextCollection]
    Collection --> Context[DbContext]
    Scope -.-> CallContext[CallContext/AsyncLocal]
    Locator[IAmbientDbContextLocator] -.-> CallContext
```

## Usage Patterns

### Business Logic (Service Layer)
Wrap business transactions in a `using` block.
```csharp
using (var scope = _scopeFactory.Create()) {
    var repo = new MyRepository(); // Resolves via IAmbientDbContextLocator
    // ... logic ...
    scope.SaveChanges();
}
```

### Parallel Tasks
Must suppress ambient context to prevent thread-safety violations.
```csharp
using (_scopeFactory.SuppressAmbientContext()) {
    Task.Run(() => { /* New scope or no scope */ });
}
```

## Critical Rules
1.  **No Parallelism**: Never share `DbContextScope` across threads. Use `SuppressAmbientContext` before `Task.Run`.
2.  **Atomic Commits**: `DbContextScope` is not a distributed transaction coordinator. Keep business transactions within a single `DbContext` type.
3.  **Disposal**: Always dispose `DbContextScope` and `RepositoryBase` instances.
4.  **ReadOnly**: Use `CreateReadOnly` for queries to disable `AutoDetectChangesEnabled` for performance.