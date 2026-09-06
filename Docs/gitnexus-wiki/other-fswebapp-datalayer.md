# Other — FsWebApp-DataLayer

# FsWebApp-DataLayer: FSDashboard.Model

Data model layer for FsWebApp dashboard. Defines core types for alerting, health state, performance, configuration, and widget/filtering. Used by repository, API, and UI layers for all dashboard data operations.

---

## Purpose

Model dashboard data entities. Standardize alert, health, performance, and widget/filter objects. Enable serialization, filtering, and configuration for dashboard backend and frontend.

---

## Key Components

### Alert and Health State

- **AlertState**: Enum. Dashboard alert status (`OffLine`, `Critical`, `Warning`, `Information`, `OnLine`, `Unknown`). Used for alerting, coloring, and filtering.
- **ResolutionState**: Enum. Alert lifecycle (`Unknown`, `New`, `Awaiting`, `Assigned`, `Acknowledged`, `Scheduled`, `Resolved`, `Closed`).
- **AlertStateColor**: Maps `AlertState` to `System.Drawing.Color`. Used for UI coloring.

### Dashboard Data Entities

- **DashboardData**: Base class. Holds common fields (group, host, owner, alert/health state, value, etc). Used by all dashboard data types.
- **FsDbAlert**: Inherits `DashboardData`. Adds alert-specific fields (resolution state, priority, repeat count, timestamps).
- **FsDbHealthState**: Inherits `DashboardData`. Health state data.
- **FsDbPerformance**: Inherits `DashboardData`. Adds `ObjectName`, `Unit` for performance metrics.
- **FsDbTag**: Tagging support (ID, tag string).

### Filtering and Query

- **FsDbAlertFilter**: Inherits `FsDbAlert`. Adds filter fields (search, query, value/date ranges, alert/health state filter, split by, is empty).
- **FsDbHealthStateFilter**: Inherits `FsDbHealthState`. Same as above, for health state.
- **FsDbPerformanceFilter**: Inherits `FsDbPerformance`. Adds filter fields, value/date ranges, formula, is empty.
- **WidgetFilter**: For dashboard widgets. Holds filter expression (`And`, `Or`, `Not`), references to alert/health/performance filters, and nested filters.

### List Wrappers

- **FsDbAlertList**: `List<FsDbAlert>`. Used for batch alert results.
- **FsDbHealthStateList**: `List<FsDbHealthState>`. Batch health state results.
- **FsDbPerformanceList**: `List<FsDbPerformance>`. Batch performance results.

### Configuration

- **DashboardConfiguration**: Dashboard cache and update settings. Handles cache folder/file, SQLite cache path, update intervals, and property change notification.
- **FsDashboardConfig**: Simple config key/value with update timestamp.
- **FsNagiosConfiguration**: Nagios DB connection/config (server, port, user, password, cache, filters).
- **FsScomConfiguration**: SCOM DB connection/config (data source, DB, user, password, cache, filters).

### View Models

- **FsDashboardView**: Base for dashboard UI objects. Adds display fields, coloring, visibility, and computed properties.
- **FsAlertView**, **FsHealthStateView**, **FsPerformanceView**: Extend `FsDashboardView` for alert, health, and performance UI.
- **FsConnectorInfo**, **FsConnectorStateView**: Connector status and summary.
- **ApiRequestConfig**: Paging, sorting, color, and value config for API requests.
- **ColorRange**: Value-to-color mapping for UI.
- **StatusDataItem**, **StatusDataMappingFormat**, **StatusUrlFormat**: For status data and mapping.
- **TopNAnalysisView**, **TopNGroupAnalysisView**, **TopNHealthStateAnalysisView**, **TopNPerfAnalysisView**, **TopNWidgetAnalysisView**: For top-N analysis and grouping in dashboard.
- **HealthStateSummary**: Aggregated health state counts and percentages.

### Widget Support

- **Widget**: Dashboard widget definition (ID, labels, type, filters, config).
- **WidgetSetting**: Persisted widget settings (ID, label, type, filters, config, creator, modification time).
- **WidgetType**: Enum (`HealthState`, `Performance`, `Alert`).
- **FilterExpression**: Enum (`And`, `Or`, `Not`).

---

## Data Flow and Integration

- Repository layer uses these models for all DB operations.
- API layer serializes/deserializes these models for REST endpoints.
- UI layer binds to ViewModel classes for rendering.
- Filtering classes (`FsDbAlertFilter`, etc) used for query construction and search.
- Configuration classes (`DashboardConfiguration`, `FsNagiosConfiguration`, `FsScomConfiguration`) used for connection and cache management.
- Widget and filter classes power dashboard customization.

---

## Example: Alert Data Flow

```mermaid
flowchart TD
    subgraph DataLayer
        A[DashboardData]
        B[FsDbAlert]
        C[FsDbAlertFilter]
        D[FsDbAlertList]
    end
    subgraph Repository
        E[FsDashboardRepository]
    end
    subgraph API
        F[API Controller]
    end
    subgraph UI
        G[FsAlertView]
    end

    A --> B
    B --> C
    B --> D
    D --> E
    E --> F
    F --> G
```

---

## Usage Patterns

- **Create alert**: Instantiate `FsDbAlert`, set fields, add to `FsDbAlertList`.
- **Filter alerts**: Use `FsDbAlertFilter`, set search/query/range fields, pass to repository.
- **Configure dashboard**: Set properties on `DashboardConfiguration` or `FsNagiosConfiguration`.
- **Widget setup**: Define `Widget`, set `WidgetFilter` tree, assign `ApiRequestConfig`.
- **UI binding**: Use `FsAlertView`, `FsHealthStateView`, `FsPerformanceView` for display.

---

## Notes

- All models serializable. Used for JSON/XML transport.
- Filtering supports both direct property matching and range queries.
- Color mapping centralized in `AlertStateColor` and `ColorRange`.
- Property change notification in config classes for UI/reactivity.
- No business logic here — pure data and config.

---

## Extending

- Add new alert/health/performance fields: extend base classes.
- Add new widget/filter types: extend `WidgetType`, `WidgetFilter`.
- Add new config: extend config classes, keep property change notification.

---

## Security

- Passwords in config classes are encrypted (`.Encrypt()`).
- No direct DB access here; repository layer handles DB.

---

## Summary

FSDashboard.Model is the backbone for all dashboard data. All alert, health, performance, config, and widget data flows through these types. Change here affects all layers. Keep models lean, only add fields needed by UI, API, or repository.