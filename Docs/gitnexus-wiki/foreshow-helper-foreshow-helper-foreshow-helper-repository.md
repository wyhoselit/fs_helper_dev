# Foreshow.Helper — Foreshow.Helper-Foreshow.Helper.Repository

# Foreshow.Helper.Repository

Module manage database connections, Entity Framework `DbContext` lifetimes, and unit-of-work patterns. Support SQL Server, MySQL, and SQLite.

## Core Pattern: DbContextScope

Module implement `DbContextScope` pattern. Manage `DbContext` instances across service boundaries without passing context objects.

### Key Components

*   **`IDbContextScopeFactory`**: Create scopes. Use `Create()` for read/write, `CreateReadOnly()` for queries.
*   **`IDbContextScope`**: Manage business transaction. Call `SaveChanges()` to commit all contexts in scope.
*   **`IAmbientDbContextLocator`**: Find existing context in current execution flow. Use in repositories.
*   **`DbContextCollection`**: Internal container. Lazily instantiate contexts. Handle atomic `Commit` or `Rollback`.

### Execution Flow

```mermaid
graph TD
    Factory[DbContextScopeFactory] -->|Create| Scope[DbContextScope]
    Scope -->|Owns| Coll[DbContextCollection]
    Coll -->|Lazy Load| DB[DbContext Instances]
    Locator[AmbientDbContextLocator] -->|Find| Scope
```

### Usage Rules

1.  **Nesting**: Scopes can nest. Inner scope join ambient scope by default.
2.  **Async**: Support `await`. Use `SuppressAmbientContext()` before `Task.Run` to prevent multi-thread context access.
3.  **Disposal**: Always wrap in `using` block. Uncommitted read/write scopes rollback on disposal.

## Connection Management

### `DbSetting` Model
Store connection metadata: `DataSource`, `Database`, `UserName`, `Password`, `IntegratedSecuity`.

### `ConnectionExtensions`
Convert `DbSetting` to connection strings or objects.
*   `ToSqlConnection()`: Return `SqlConnection`.
*   `ToSqlConnectionString()`: Build string with `MultipleActiveResultSets=true`.
*   `ToEfConnectionString()`: Build Entity Framework metadata string (`res://*/`).
*   `ChangeDatabase()`: Extension for `DbContext`. Swap connection string at runtime.

### `MultipleDbConfiguration`
`DbConfiguration` implementation. Register providers for:
*   **MySQL**: `MySql.Data.MySqlClient`.
*   **SQLite**: `System.Data.SQLite`.
*   **SQL Server**: Default provider.

## Repository Base

`RepositoryBase<C>` provide generic CRUD for `DbContext` type `C`.

*   **`Get<T>`**: Retrieve single entity. Use `ReadUncommitted` isolation level.
*   **`GetList<T>`**: Return `IQueryable<T>`.
*   **`Save<T>` / `Update<T>`**: Wrap `SaveChanges` in `OperationStatus` result.
*   **`AllowSerialization`**: Toggle `ProxyCreationEnabled`. Set `true` to allow DTO serialization.

## POCO Generation
`DbTablesPocoClass.tt` provide T4 template. Generate C# classes from SQL Server schema. Map SQL types (e.g., `nvarchar` to `string`, `uniqueidentifier` to `Guid`).

## Error Handling
*   **`RepositoryActionResult<T>`**: Wrap entity with `RepositoryActionStatus` (Ok, Created, NotFound, Error).
*   **Logging**: Use `log4net`. Log connection failures and scope disposal errors.

→ skipped: Distributed Transaction Coordinator (DTC) support, add when multi-DB atomic commit required.
→ skipped: Automated migration triggers, add when schema versioning needed.