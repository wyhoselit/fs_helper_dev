# FsWebApp — Repository

# FsDashboard.Repository Module

Data aggregation layer for dashboard metrics. Collects health state and performance telemetry from Nagios and SCOM backend systems, transforms raw data into structured analysis models, applies multi-tiered caching, and maps property queries to view models.

```mermaid
graph TD
    Client[Dashboard Query Request] --> Repo[FsDashboardRepository]
    Repo --> Engine[FsDashboardEngine]
    Engine --> MemCache[InMemoryCache]
    Engine --> SqlCache[SqlLiteCacheRepository]
    Engine --> NagiosEng[NagiosEngine]
    Engine --> ScomEng[ScomEngine]
    NagiosEng --> NagiosDB[(Nagios DB / MySQL)]
    ScomEng --> ScomDB[(SCOM DB / SQL Server)]
    Engine --> Ext[FsDashboardExtentions]
    Ext --> VM[TopN Views / StatusDataItem]
```

---

## Core Components

### 1. FsDashboardRepository (`IFsDashboardRepository`)
Primary interface and entry point.
- **`GetDashboardDataItem(string query)`**: Dispatches incoming path query to controller handlers based on `DashboardController` (`HealthState`, `Performance`, `Alert`).
- **`GetTopNHealthStateGroupAnalysisView(FsDbHealthStateFilter filter)`**: Returns aggregated host-group view cached by filter hash.
- **`GetTopNHealthStateAnalysisView(FsDbHealthStateFilter filter)`**: Returns flat top-N host health view.
- **`GetPerformanceViews(FsDbPerformanceFilter filter)`**: Returns raw/normalized performance records.
- **`GetTopNPerfAnalysisView(FsDbPerformanceFilter filter)`**: Aggregates top performance metrics and summary statistics.
- **`GetTStarTelPerfItem(string query)`**: Computes aggregated resource metrics (CPU, Memory, Disk) for telecom dashboard queries.

### 2. FsDashboardEngine
Internal orchestrator. Manages synchronization and two-level caching.
- **Two-tier Cache**:
  1. `InMemoryCache`: L1 in-process memory cache for filtered queries.
  2. `SqlLiteCacheRepository`: L2 local SQLite database cache for full datasets fetched from external collectors.
- **`GetAllFsDbHealthStateList`**: Fetches Nagios state data via SQLite cache fallback.
- **`GetAllFsDbPerformanceList`**: Merges Nagios and SCOM performance series through SQLite cache.
- **Filter Functions**: `FsDbHealthStateFilter()` and `FsDbPerformanceFilter()` execute LINQ predicate filters against cached lists.

### 3. External Integration Engines

#### Nagios Engine (`NagiosEngine`, `NagiosExtensions`)
- Wraps `FSHelper.Nagios.Repository.NagiosRepository`.
- **`GetAllNagiosHealthStateData(NagiosServiceStateFilter)`**: Queries MySQL status DB. Maps `NagiosServiceStateViews` to `FsDbHealthStateList`.
- **`GetAllNagiosPerformanceData(NagiosServiceStateFilter)`**: Queries Nagios performance payload. Maps `NagiosServicePerformanceRawView` to `FsDbPerformanceList`.
- Maps state integers: `0` $\to$ `AlertState.OnLine`, non-zero $\to$ `AlertState.OffLine`.

#### SCOM Engine (`ScomEngine`, `ScomExtensions`)
- Wraps `FSHelper.Scom.Repository.ScomRepository`.
- **`GetAllScomPerformance(ScomPerformanceDataFilter)`**: Queries SCOM data warehouse. Maps `ScomPerformanceDataViews` to `FsDbPerformanceList`.
- Maps health codes: `1` $\to$ `AlertState.Critical`, `2` $\to$ `AlertState.Warning`, `3` $\to$ `AlertState.Critical`, default $\to$ `AlertState.Unknown`.

---

## Query Engine & Filtering

### Query Parsing (`FsDashboardQueryExtensions`)
Parses URI-style query strings into strongly typed filter models using reflection:
- `FsDashboardFilter<T>()`: Instantiates target model (`FsDbHealthStateFilter` or `FsDbPerformanceFilter`).
- Property injection: Matches URL query parameters directly against class property names (case-insensitive string reflection).
- Alias matching: Maps shorthand keys (e.g., `servicename|rulename:` $\to$ `MonitorName`, `alias|a` $\to$ `HostAlias`).

### In-Memory Filtering (`FsDashboardExtentions.Filter`)
Filters `FsDbHealthStateList` and `FsDbPerformanceList` across multiple string and range predicates:
- String delimiters: Splits criteria using `filter.SplitBy` and matches substrings against `Group`, `HostAlias`, `DisplayName`, `FullName`, `Host`, `HostPath`, `RuleName`, `Description`, `ObjectName`, `RawData`, `Url`, `SourceConnector`.
- Boolean filters: `IsMaintenance`, `IsAvailable`.
- Range filters: `ModifiDateRange.Includes(ModificationTime)`, `ValueRange.Includes(Value)`.

---

## Performance & State Transformations

### Metric Aggregation Logic (`GetTStartTelDataItem`)
Processes raw performance metrics into composite health indicators:
- **CPU (`TotalAvgCpu`)**: Finds objects containing `idle` (calculates $100 - \text{Value}$) and `5_min_avg_Load#0`. Computes arithmetic mean across series.
- **Memory (`TotalAvgMemory`)**: Calculates used memory (`#0` objects) as percentage of total allocated memory (`#4` objects).
- **Disk (`TotalAvgDisk`)**: Normalizes units (multiplies `Gb` by 125 for MB alignment). Calculates total disk usage percentage: $\frac{\sum \text{Used Disk}}{\sum \text{Total Disk}} \times 100$.

### Unit Normalization (`GetMeasurable`)
Uses `UnitConversionLib` to register and scale units:
- Base bits `b`, bytes `B` ($8\text{b}$), kilobits `Kb` ($1000\text{b}$), kilobytes `KB` ($1000\text{B}$), megabytes `MB`, gigabytes `GB`.
- Handles parse failures by falling back to unit count `#`.

---

## Data Mapping & OPC/SCADA Export (`StatusMappingHelper`)

Builds path mapping tables between OPC browse paths and repository query endpoints.
- **`TopNHealthStateGroupAnalysisViewMappingCsv`**: Exports CSV mapping configurations for UI integration.
- Path translation: Normalizes internal member names to UI display paths (e.g., `AlertStateColor/Value` $\to$ `AlertLevel/Description`, `HostAlias/Value` $\to$ `FullName/Value`).
- Strips unneeded runtime properties (`RawData`, `IsMaintenance`, `AnalysisValue`, `SourceConnector`) from external client schemas.