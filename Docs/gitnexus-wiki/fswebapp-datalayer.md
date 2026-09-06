# FsWebApp — DataLayer

# FsDashboard.Model

Core data models for FsWebApp dashboard. Defines entities, filters, view models for monitoring data (health state, performance, alerts). Connectors (SCOM, Nagios, etc.) map source data to these models.

## Purpose

Unified data layer for dashboard. Abstracts different monitoring systems (SCOM, Nagios, SiteScope, NetIQ). Provides common structures for querying, filtering, displaying status.

## Key Components

### Core Enums & Configuration

**AlertState** (`AlertState.cs`)
Enum for monitoring states. Maps to colors, severity.
- `OffLine` (10), `Critical` (20), `Warning` (30), `Information` (40), `OnLine` (50), `Unknown` (100)
- XML serializable for interoperability.

**AlertStateColor** (`AlertStateColor.cs`)
Default color mapping for each `AlertState`. Used by UI for consistent coloring.

**DashboardConfiguration** (`DashboardConfiguration.cs`)
Central configuration for caching, update rates.
- `CacheFolder`, `CacheFileName`: Location for SQLite/file cache.
- `AutoUpdateCache`, `AutoUpdateRate`: Background refresh settings.
- `UseSqLiteCache`: Toggle between SQLite and file cache.
- `SQLiteCachePath`: Computed path to SQLite database.
- Implements `INotifyPropertyChanged` for runtime updates.

**DashboardController** (`DashboardController.cs`)
Enum for data controller types: `Performance`, `HealthState`, `State`, `Alert`, `Unknown`. Used for routing/processing.

**ResolutionState** (`ResolutionState.cs`)
Enum for alert resolution status: `New`, `Awaiting`, `Assigned`, `Acknowledged`, `Scheduled`, `Resolved`, `Closed`, `Unknown`.

### Data Entities

All entities inherit from `DashboardData`.

**DashboardData** (`DashboardData.cs`)
Base class for all monitoring data items. Contains common properties:
- `FsKey`, `Guid`, `IntId`: Unique identifiers.
- `Group`, `TopGroup`, `Host`, `Location`, `Owner`: Organizational attributes.
- `DisplayName`, `FullName`, `MonitorName`: Display strings.
- `AlertState`, `HealthState`: Current state enums.
- `Value`: Numeric value (for performance).
- `ModificationTime`, `UpdateTime`: Timestamps.
- `InMaintenance`, `IsAvailable`: Status flags.
- `Url`, `SourceConnector`: Source information.
- String properties auto-unescape via `UrlUnescape()`.

**FsDbHealthState** (`FsDbHealthState.cs`)
Health/status data. Inherits `DashboardData`. No additional fields.

**FsDbPerformance** (`FsDbPerformance.cs`)
Performance/counter data. Adds `ObjectName`, `Unit`.

**FsDbAlert** (`FsDbAlert.cs`)
Alert/incident data. Adds:
- `AlertStringName`, `AlertStringDescription`
- `ResolutionState`, `Priority`, `Severity`
- `RepeatCount`, `ResolvedBy`
- Timestamps: `TimeRaised`, `TimeAdded`, `LastModified`, `TimeResolved`, `TimeResolutionStateLastModified`

### Filter Classes

Used for querying repositories. Inherit from data entities, add filter properties.

**FsDbHealthStateFilter** (`FsDbHealthStateFilter.cs`)
Filter for health state data.
- `Title`: Filter title.
- `ModifiDateRange`: `DateRange` for modification time.
- `ValueRange`: `DoubleRange` for numeric value.
- `AlertFilter`, `HealthStateFilter`: State filter strings.
- `Search`/`S`, `Query`/`Q`: Text search.
- `SplitBy`: Token delimiter (default space).
- `IsEmpty`: Checks if filter is effectively empty.

**FsDbPerformanceFilter** (`FsDbPerformanceFilter.cs`)
Filter for performance data.
- Adds `Formula` for calculated values.
- `ModifiyDateRange`, `ValueRange` as nullable properties (`ModDateFrom`, `ModDateTo`, `ValueFrom`, `ValueTo`).
- `AlertStateFilter`, `HealthStateFilter`.

**FsDbAlertFilter** (`FsDbAlertFilter.cs`)
Filter for alert data.
- Similar to `FsDbHealthStateFilter`, includes `ResolutionState` filtering.

### Lists

Typed collections for data entities:
- `FsDbHealthStateList` (`FsDbHealthStateList.cs`)
- `FsDbPerformanceList` (`FsDbPerformanceList.cs`)
- `FsDbAlertList` (`FsDbAlertList.cs`)

### View Models

UI-focused classes, include display formatting, colors.

**FsDashboardView** (`ViewModel/FsDashboardView.cs`)
Base view model. Adds:
- `Row` index.
- Display properties: `UpdateTimeDisplay`, `ModificationTimeDisplay`, `AgeInSecond`.
- Color properties: `AlertStateColor`, `HealthStateColor` with inverted text colors.
- `IsMonitored` computed property.
- `ValueDisplay` formatted string.

**FsHealthStateView** (`ViewModel/FsHealthStateView.cs`)
View model for health state. Inherits `FsDashboardView`.

**FsPerformanceView** (`ViewModel/FsPerformanceView.cs`)
View model for performance. Adds `ObjectName`, `Unit`, `ValueColor`, `ValueTextColor`.

**FsAlertView** (`ViewModel/FsAlertView.cs`)
View model for alerts. Adds alert-specific properties: `ResolutionStateDesc`, `ResolutionStateColor`, `SeverityDesc`, `TimeRaisedAge`, etc.

**TopNAnalysisView** (`ViewModel/TopNAnalysisView.cs`)
Aggregated view for "Top N" analysis. Contains:
- `HealthStateSummary`, `AlertSummary`: Counts and percentages.
- `AnalysisValue`: Statistical data (min, max, avg, etc.).
- `HealthStateView`, `PerformanceView`, `AlertAnalysisView` lists.
- `TopNDataTable` dynamic data table for binding.
- `ApiRequestConfig` for request parameters.

**TopNGroupAnalysisView** (`ViewModel/TopNGroupAnalysisView.cs`)
Grouped analysis view. Adds `FsGroupByViews` list.

**FsConnectorStateView** (`ViewModel/FsConnectorStateView.cs`)
Status view for data connectors. Shows counts, `AlertState`, `UpdateRange`.

**ApiRequestConfig** (`ViewModel/ApiRequestConfig.cs`)
Configuration for API requests: paging, sorting, color ranges, thresholds.

**ColorRange** (`ViewModel/ColorRange.cs`)
Defines min/max range with associated HTML color.

**FsDashboardQuery** (`ViewModel/FsDashboardQuery.cs`)
Parses query strings into dictionaries. Supports replace dictionaries for string substitution.

### Widget Models

**Widget** (`Widget/Widget.cs`)
Dashboard widget definition: `WidgetId`, `Label`, `Name`, `Type` (`HealthState`, `Performance`, `Alert`), `Filters`, `Config`.

**WidgetFilter** (`Widget/WidgetFilter.cs`)
Filter expression for widgets. Can contain `HealthStateFilter`, `PerformanceFilter`, `AlertFilter`, nested `WigetFilters`.

**WidgetSetting** (`Widget/WidgetSetting.cs`)
Persistence model for widget settings (database entity).

### Connector Configurations

**FsScomConfiguration** (`FsScomConfiguration.cs`)
Configuration for SCOM connector: data source, database, credentials, cache settings. Implements `INotifyPropertyChanged`.

**FsNagiosConfiguration** (`FsNagiosConfiguration.cs`)
Configuration for Nagios connector: MySQL server, port, database, credentials, cache. Implements `INotifyPropertyChanged`.

### Supporting Classes

**FsDbPerformanceInfo** (`FsDbPerformanceInfo.cs`)
Gathers process performance counters (CPU, memory, threads) for self-monitoring.

**Theme** (`Theme.cs`)
Color theme for UI.

**FsDashboardConfig** (`FsDashboardConfig.cs`)
Simple key-value configuration entity for database storage.

## Usage

### Data Flow

1. Connectors (SCOM, Nagios, etc.) fetch raw data from monitoring systems.
2. Extension methods (e.g., `ToFsDbHealthStateList`) map raw data to `FsDbHealthState`, `FsDbPerformance`, `FsDbAlert`.
3. Repositories (`FsDashboardRepository`) store/retrieve using filters (`FsDbHealthStateFilter` etc.).
4. Business logic processes data, creates view models (`FsHealthStateView`, `TopNAnalysisView`).
5. UI (Web API, MVC) serializes view models to JSON/XML for display.

### Example: Query Health State

```csharp
var filter = new FsDbHealthStateFilter
{
    Host = "server01",
    AlertFilter = "Critical",
    ModifiDateRange = DateRange.LastHour()
};
var healthStates = await repository.GetFsDbHealthStateAsync(filter);
var views = healthStates.ToFsHealthStateView();
```

### Configuration

```csharp
var config = new DashboardConfiguration
{
    CacheFolder = @"C:\Cache",
    AutoUpdateCache = true,
    AutoUpdateRate = TimeSpan.FromMinutes(5),
    UseSqLiteCache = true
};
```

## Dependencies

- **Foreshow.Helper**: Utility methods (`UrlUnescape`, `ToJson`, `ParseQueryString`).
- **Foreshow.Helper.Model**: `DateRange`, `DoubleRange`, `AnalysisValue`.
- **Newtonsoft.Json**: JSON serialization.
- **log4net**: Logging.
- **System.Drawing**: Colors (`AlertStateColor`).

## Architecture Diagram

```mermaid
graph TD
    A[Connectors<br/>SCOM/Nagios/SiteScope] -->|Raw Data| B[Extension Methods]
    B -->|Map| C[Data Entities<br/>FsDbHealthState/FsDbPerformance/FsDbAlert]
    C --> D[Repositories<br/>Filter & Query]
    D --> E[View Models<br/>FsHealthStateView/TopNAnalysisView]
    E --> F[UI/API<br/>JSON/XML Output]
    G[DashboardConfiguration] -->|Configures| D
    H[ApiRequestConfig] -->|Parameterizes| E
```

## Notes

- String properties use `UrlUnescape()` automatically to handle encoded values.
- Filter classes have `IsEmpty` to avoid unnecessary queries.
- View models include color properties for UI consistency.
- `INotifyPropertyChanged` used in configuration classes for dynamic updates.
- SQLite caching optional; file cache fallback.