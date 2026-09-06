# FsWebApp — Connector

# FSHelper.Nagios — Connector Module

## Purpose

FSHelper.Nagios provides a data access layer for querying Nagios monitoring data from MySQL databases. It exposes service state (health) and performance metrics through a repository pattern with dual-layer caching (in-memory + SQLite). The module parses Nagios perfdata strings into structured `NagiosPerfValue` objects for downstream consumption by dashboards and alerting systems.

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────────┐
│                        FSHelper.Nagios                          │
├──────────────────────┬──────────────────────────────────────────┤
│      .Model          │              .Repository                 │
├──────────────────────┼──────────────────────────────────────────┤
│  MysqlDbSetting      │  NagiosRepository (INagiosRepository)   │
│  NagiosConfiguration │  ├─ HealthState (GetServiceStateViews)  │
│  NagiosDb Entities   │  ├─ Performance (GetPerformanceViews)   │
│  View Models         │  └─ Core (caching, config, connection)  │
│  Filter Classes      │  NagiosDbContext (EF6 + MySQL)          │
│  Cache DTOs          │  NagiosExtensions (parsing, filtering)  │
└──────────────────────┴──────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                      Caching Layer                              │
│  InMemoryCache (short-term, per-request)                        │
│  SqLiteCacheRepository (persistent, survives restarts)          │
└─────────────────────────────────────────────────────────────────┘
```

## Key Components

### 1. Configuration (`NagiosConfiguration`, `MysqlDbSetting`)

**NagiosConfiguration** — Central configuration object implementing `INotifyPropertyChanged`. Manages:
- MySQL connection via `MysqlDbSetting` (server, port, database, credentials)
- Cache TTL (`CacheDatabaseTime`, default 3 minutes)
- Cache folder/file naming (`CacheFolder`, `CacheFileName`)
- Generates unique `ConfigId` and SQLite cache path (`NagiosCachePath`)

```csharp
var config = new NagiosConfiguration("localhost", 3306, "nagios", "user", "pass");
config.CacheDatabaseTime = TimeSpan.FromMinutes(5);
config.CacheFolder = @"C:\Cache\Nagios";
```

**MysqlDbSetting** — Immutable-ish settings bag with `IsComplete` validation. Implements property change notification for reactive config updates.

### 2. Database Entities (`NagiosDb/*`)

EF6 Code-First mappings to Nagios XI/NDOUtils schema:

| Entity | Table | Key Fields |
|--------|-------|------------|
| `NagiosHosts` | `nagios_hosts` | `HostId`, `HostObjectId`, `HostAlias`, `HostAddress` |
| `NagiosServices` | `nagios_services` | `ServiceId`, `ServiceObjectId`, `HostObjectId`, `ServiceDisplayName` |
| `NagiosServiceStatus` | `nagios_servicestatus` | `ServiceStatusId`, `ServiceObjectId`, `CurrentState`, `Perfdata`, `Output`, `StatusUpdateTime` |
| `NagiosHostGroups` | `nagios_hostgroups` | `HostgroupId`, `GroupAlias` |
| `NagiosHostgroupMembers` | `nagios_hostgroup_members` | `HostgroupMemberId`, `HostGroupId`, `HostObjectId` |

**NagiosDbContext** — Uses `MySql.Data.Entity` with `MultipleDbConfiguration` for multi-provider support. Command timeout: 5 minutes. Lazy loading disabled.

### 3. View Models

**NagiosServiceStateView** — Flattened join of service + host + hostgroup + status. Primary DTO for health state queries.

```csharp
public class NagiosServiceStateView {
    string Id;                    // "ServiceId:HostObjectId"
    string HostGroup, HostAlias, HostDisplayName, HostAddress;
    string ServiceDisplayName;
    int ServiceCurrentState;      // 0=OK, 1=WARN, 2=CRIT, 3=UNKNOWN
    string ServicePerfData;       // Raw perfdata string
    string ServiceOutput;         // Plugin output text
    DateTime StatusUpdateTime;
}
```

**NagiosServicePerformanceView** — Inherits `NagiosServiceStateView`, adds parsed `NagiosPerfValues` (lazy-evaluated property).

**NagiosPerfValue** — Single metric: `Amount` (double), `Unit` (string), `Description` (string). Handles `Double.MinValue` → `NaN` conversion.

**NagiosServicePerformanceRawView** — One row per perf metric (exploded view). Adds `NagiosPerfValue` to base performance view.

### 4. Filtering (`NagiosServiceStateFilter`)

Inherits `NagiosServiceStateView` + adds range filters:
- `ServiceCurrentStateRange` (`DoubleRange`)
- `ServiceUpdateRange` (`DateRange`)
- `SplitBy` (delimiter for multi-value filters, default `" "`)

`Filter()` extension method applies all non-null/non-empty properties as `OR` within each field, `AND` across fields.

```csharp
var filter = new NagiosServiceStateFilter {
    HostGroup = "XWS POS",           // matches XWS OR POS
    ServiceDisplayName = "CPU Mem",  // matches CPU OR Mem
    ServiceCurrentStateRange = new DoubleRange(1, 2), // WARN or CRIT
    SplitBy = " "
};
var results = allServices.Filter(filter);
```

### 5. Repository (`NagiosRepository`)

Implements `INagiosRepository`. Partial class split across:
- **Core** — Constructor, config, caching infrastructure, connection management
- **HealthState** — `GetServiceStateViews()`, `GetAllServiceData`, `GetNagiosServicesDataFromDb()`
- **Performance** — `GetPerformanceViews()`, `GetPerformanceRawViews()`, `GetAllPerformanceData`

#### Data Flow

```
GetServiceStateViews(filters)
    │
    ├─► _cacheData.GetOrSet("GetServiceStateViews" + filterHash + connStr, ttl)
    │       │
    │       └─► GetAllServiceData (cached separately)
    │               │
    │               └─► GetNagiosServicesDataFromDb()
    │                       │
    │                       └─► EF LINQ join: Services ⨝ Status ⨝ Hosts ⨝ HostgroupMembers ⨝ HostGroups
    │                               ▼
    │                       Project to NagiosServiceStateView list
    │
    └─► Apply filters in memory (NagiosExtensions.Filter)
```

#### Caching Strategy

| Cache | Scope | TTL | Key Pattern |
|-------|-------|-----|-------------|
| `_cacheData` (InMemoryCache) | Process | `CacheDatabaseTime` (3min) | `MethodName` + `filterJson` + `connStr` |
| `_sqLiteCache` (SqLiteCacheRepository) | File | `CacheDatabaseTime` | Type.FullName + `connStr` |

Memory cache invalidated on config property changes (`PropertyChanged` → `CleanCache()`). SQLite cache path derived from `NagiosConfiguration.NagiosCachePath`.

#### Performance Data Parsing

`NagiosExtensions.PerfDataToDictionary()` → `NagiosServicePerformanceView.NagiosPerfValues`:

1. Split perfdata by spaces (key=value pairs)
2. Convert to query string (`key=val1|val2|val3&key2=...`)
3. Parse each value segment with regex: `^(([\.|\d]+\.?\d*)([Ee][+-]?(\d+))?)\s?(.*?)$`
4. Extract numeric value, unit, description with index suffix (`@v0`, `@v1`...)

Example perfdata: `'cpu_user'=5.2%;80;90 'cpu_sys'=2.1%`
→ Two `NagiosPerfValue`: `{Amount:5.2, Unit:"%", Description:"cpu_user@v0"}`, `{Amount:2.1, Unit:"%", Description:"cpu_sys@v0"}`

### 6. Extensions (`NagiosExtensions`)

Static helpers:
- `ToPerformanceViews()` — `List<StateView>` → `PerformanceViews`
- `ToPerformanceRawViews()` — Explode each perf metric to separate row
- `GetPerfValues()` — Standalone perfdata string parsing
- `PerfDataToDictionary()` / `PerfDataToQueryString()` — Core parsing logic
- `Filter()` — In-memory filtering on `NagiosServiceStateViews`
- `ToConnectionString()` — `MysqlDbSetting` → MySQL connection string

## Integration Points

### Upstream Consumers

| Consumer | Location | Usage |
|----------|----------|-------|
| `NagiosEngine` | `Helper/Nagios/NagiosEngine.cs` | `GetAllNagiosHealthStateData()`, `GetAllNagiosPerformanceData()` |
| `FsDashboardRepository` | `Connectors/Nagios/FsDashboardRepository.HealthState.cs`, `.Performance.cs` | `GetNagiosFsDbHealthStateList()`, `GetNagiosFsDbPerformanceList()` |
| `NagiosModule` | `Modules/Connector/NagiosModule.cs` | Nancy module endpoints |
| `WebAppRepository` | `Connectors/Nagios/WebAppRepository.Nagios.cs` | `GetNagiosConfigConnectionState()` |

### Downstream Dependencies

| Dependency | Purpose |
|------------|---------|
| `Foreshow.Helper` | `InMemoryCache`, `OperationStatus`, `DateRange`, `DoubleRange`, string extensions (`IsEmpty`, `RegMatch`, `FormatString`) |
| `Foreshow.Helper.Model` | Base model classes, `ToJson()`, `CopyFrom()` |
| `Foreshow.Helper.Repository` | `RepositoryBase<TContext>`, `ISqLiteCacheRepository` |
| `FSHelper.Repo.SqLite` | `SqLiteCacheRepository` implementation |
| `EntityFramework 6.1.3` + `MySql.Data 6.9.9` | ORM + MySQL provider |
| `log4net` | Logging |
| `Newtonsoft.Json 10.0.3` | Serialization |

## Usage Examples

### Basic Repository Setup

```csharp
var config = new NagiosConfiguration("nagios-db", 3306, "nagios", "reader", "secret");
config.CacheDatabaseTime = TimeSpan.FromMinutes(10);

using (var repo = new NagiosRepository(config)) {
    // Health state
    var allServices = repo.GetAllServiceData;
    var criticalServices = repo.GetServiceStateViews(
        new NagiosServiceStateFilter { ServiceCurrentStateRange = new DoubleRange(2, 2) });
    
    // Performance
    var perfViews = repo.GetAllPerformanceData;
    var cpuPerf = repo.GetPerformanceRawViews(
        new NagiosServiceStateFilter { ServiceDisplayName = "CPU" });
}
```

### Filtering Patterns

```csharp
// Multiple host groups, specific hosts, state range
var filter = new NagiosServiceStateFilter {
    HostGroup = "Web DB",           // Web OR DB
    HostAlias = "prod-web-01 prod-web-02",  // specific hosts
    ServiceCurrentStateRange = new DoubleRange(1, 3), // WARN+
    ServiceUpdateRange = new DateRange(DateTime.Now.AddHours(-1), DateTime.Now)
};
var results = repo.GetServiceStateViews(filter);
```

### Perfdata Exploration

```csharp
var rawViews = repo.GetPerformanceRawViews();
foreach (var rv in rawViews.Where(r => r.NagiosPerfValue.Unit == "%")) {
    Console.WriteLine($"{rv.HostAlias}/{rv.ServiceDisplayName}: {rv.NagiosPerfValue.Description} = {rv.NagiosPerfValue.Amount}%");
}
```

## Testing

`FSHelper.Nagios.RepositoryTests` contains integration tests against live Nagios MySQL database. Key tests:
- `CanConnectDataBaseTest` — Verifies DB connectivity
- `GetServiceDataTest` — Basic service state retrieval
- `GetPeformanceRawViewsFilterTest` — Filtered performance queries
- `PerfDataToDictionaryTest` / `PerfDataToQueryStringTest` — Parsing validation
- `eStoreVmbCpuTest` / `MemTest` / `DiskTest` — Real-world metric aggregation using `UnitConversionLib`

Run with: `dotnet test FSHelper.Nagios.RepositoryTests.csproj` (requires accessible Nagios MySQL instance).

## Configuration Notes

- **Connection string format**: `server={host};port={port};database={db};uid={user};Pwd={pass};`
- **SQLite cache location**: `%TEMP%\.Cache\Nagios-{server}-{port}-{database}.db`
- **Cache TTL**: Default 3 minutes. Adjust via `NagiosConfiguration.CacheDatabaseTime`
- **Command timeout**: 5 minutes (hardcoded in `NagiosDbContext`)
- **Logging**: log4net configured via `FSHelper.Log.config` (assembly attribute)

## Common Issues

| Issue | Cause | Resolution |
|-------|-------|------------|
| `MySql.Data` version conflicts | Multiple MySQL connector versions in GAC | Binding redirects in `app.config` (see test project) |
| SQLite interop missing | `System.Data.SQLite.Core` native DLLs not copied | Ensure `x86`/`x64` `SQLite.Interop.dll` in output (test project does this) |
| Empty perfdata | Service has no performance data | `ToPerformanceViews()` filters out empty `ServicePerfData` |
| Cache stale | Config changed but cache not invalidated | `PropertyChanged` handler clears memory cache; SQLite cache auto-expires |

## Extension Points

1. **Custom perfdata parsing** — Override `NagiosServicePerformanceView.NagiosPerfValues` or use `NagiosExtensions.GetPerfValues()` directly
2. **Additional filters** — Extend `NagiosServiceStateFilter` with new properties; `Filter()` uses reflection
3. **Alternative cache** — Implement `ICache` / `ISqLiteCacheRepository` for Redis, etc.
4. **New view models** — Inherit `NagiosServiceStateView` for domain-specific projections

## Version Info

- Assembly: `FSHelper.Nagios.Model` / `FSHelper.Nagios.Repository`
- Version: `1.2017.17300.0822`
- Target: .NET Framework 4.6.1
- Output: `Release.Packages\FsLibs.Nagios\` (post-build xcopy)