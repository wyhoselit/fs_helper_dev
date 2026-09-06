# Foreshow.Connector — Scom.CodeFirst.Models

# Scom.CodeFirst.Models

## Purpose
Data access layer for SCOM OperationsManager database. Maps SCOM schema to C# objects using Entity Framework 6. Enables strongly-typed queries against SCOM views.

## Architecture
Module acts as ORM bridge. Uses Code-First approach to define database views as POCOs.

```mermaid
graph LR
    SCOM_DB[(OperationsManager)] --> EF[Entity Framework]
    EF --> Models[Scom.CodeFirst.Models]
    Models --> App[Application Layer]
```

## Key Components
*   **`App.config`**: Defines `ScomOperationmanager` connection string. Targets `OperationsManagerTrend` catalog.
*   **`Views/`**: Directory structure mirroring SCOM object hierarchy.
    *   `MTV/`: Managed Type Views. Contains auto-generated mappings for SCOM Managed Type instances (e.g., `MTV_Computer`, `MTV_Dell_Server`).
    *   `P/`: Performance data views (`PerformanceCounterView`, `PerformanceDataAllView`).
    *   `R/`: Relationship and Rule views.
*   **`Scom.CodeFirst.Models.csproj`**: Library project. References `EntityFramework 6.1.3`.

## Integration
*   **Data Access**: Consumed by `Foreshow.Helper.SCOM` for MP file imports.
*   **Performance**: Used by `FSDashboard.Model` to retrieve counter data.
*   **Lifecycle**: Managed via `System.Data.Entity.DbContext`.

## Usage
1.  Reference `Scom.CodeFirst.dll`.
2.  Instantiate `DbContext` (or derived context).
3.  Query `DbSet` properties corresponding to desired SCOM view.

*Note: Module is strictly data-modeling. No business logic or internal execution flows.*