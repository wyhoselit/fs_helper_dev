# Connector Framework

# Connector Framework

## Overview
Provides unified data access for Nagios, NetIQ, and SCOM monitoring sources.  
Implements repository pattern, in‑memory cache, optional SQLite cache, and configuration‑driven DB connections.  

## Core Architecture
```mermaid
graph TD
    A[NagiosRepository] -->|uses| B[InMemoryCache]
    A -->|fallback| C[SqLiteCacheRepository]
    A -->|queries| D[NagiosDbContext]
    A -->|filters| E[NagiosExtensions.Filter]
    F[NetiqRepository] --> B
    F --> C
    F --> G[NetiqDbContext]
    F --> H[NetiqExtensions.Filter]
    I[SMComRepository] --> B
    I --> C
    I --> J[ScomDbContext]
    I --> K[ScomExtensions.Filter]
```

* `RepositoryBase<TContext>` supplies `DataContext` and DB‑connection helpers.  
* `ICache` abstraction → `InMemoryCache` (runtime) & `SqLiteCacheRepository` (persistent).  
* Configuration objects (`NagiosConfiguration`, `NetiqConfiguration`, `ScomConfiguration`) expose `GetSqlConnectionString`/`ToProviderSqlConnectionString`.  

## Common Interfaces
| Interface | Purpose |
|-----------|---------|
| `INagiosRepository` | Exposes service‑state, performance, raw‑view, DB status, config, cache API. |
| `INetiqRepository` | Exposes performance, health‑state, config, operation status. |
| `IScomRepository` (implicit via `ScomRepository`) | Exposes alert, health‑state, performance, config, operation status. |

All repositories expose `RepoOperationStatus : OperationStatus` for diagnostics.

## Repository Implementations

### NagiosRepository (`FSHelper.Nagios.Repository.NagiosRepository`)
* Constructor validates `NagiosConfiguration`, sets MySQL connection, initializes SQLite cache.  
* **Service State**  
  * `GetServiceStateViews()` → overloads accept `NagiosServiceStateFilter` or list.  
  * Internal flow: `_cacheData.GetOrSet` → `GetAllServiceData` (cached) → apply `Filter` extensions.  
* **Performance**  
  * `GetPerformanceRawViews()` / `GetPerformanceViews()` follow same cache pattern, call `ToPerformanceRawViews()` / `ToPerformanceViews()` extensions.  
* **SQLite Cache**  
  * `GetNagiosServicesFromSqLite()` reads DB via `_sqLiteCache.GetOrSet`, then maps to service views.  
* **DB Access**  
  * `GetNagiosServiceData()` builds LINQ join across `NagiosServices`, `NagiousServiceStatus`, `NagiosHosts`, `NagiosHostgroupMembers`, `NagiosHostGroups`.  
  * Returns `OperationStatus` containing `List<NagiosServiceStateView>` or exception wrapper via `OperationStatus.CreateFromException`.  
* **Change Detection**  
  * `_nagiosConfiguration_PropertyChanged` updates SQLite path & MySQL connection on relevant property changes.  

### NetiqRepository (`FsHelper.Netiq.Repository.NetiqRepository`)
* Default ctor creates default `NetiqConfiguration`.  
* `DataContext.ChangeDatabase(config.NetiqDb)` sets SQL Server connection.  
* **Performance**  
  * `GetPerformanceDataViews()` → overloads accept filter(s).  
  * Core flow: `GetAllPerformanceDataViewsFromDb` (via `GetAllPerformanceDataViewsFromCacheAsync`) → `Aggregate` filters.  
* **HealthState**  
  * `GetHealthStateDataViews()` → async pipeline: `GetAllHealthSateDataViewsFromCacheAsync` → multiple `NetiqPerformanceDataFilter` passes → `ToNetiqHealthStateDataViews`.  
  * Filters for `up-down`, `pingmachine`, `Availability for URL`, port health, service health, SQL connectivity, AD connectivity.  
* **Cache**  
  * `_cacheData.GetAsync` with `_cacheTimeSpan` (5 s).  
* **Auxiliary**  
  * `GetKSGroupName(string rawKs)` resolves virtual KS group via cached `VirtualKS`.  
  * `GetServerObjectViews` aggregates view names per server object ID.  

### ScomRepository (`FSHelper.Scom.Repository.ScomRepository`)
* Inherits `RepositoryBase<ScomDbContext>`.  
* **Alert Data**  
  * `GetAllAlertDataViewsFromDbAsync()` → LINQ join across `AlertViews`, `RuleViews`, `AvailabilityViews`, host‑group tables.  
  * Normalizes timestamps to local time.  
* **HealthState Data**  
  * `GetAllHealthStateDataViewsFromDbAsync()` → multi‑join across `States`, `Monitors`, `ManagedTypes`, `BaseManagedEntities`, `MaintenanceModes`, `AvailabilityViews`, localized texts.  
  * Post‑processes group display names, ensures UTC→Local conversion, computes unified `LastModified`.  
* **Cache**  
  * Uses same `InMemoryCache` pattern, keyed by `ScomConfiguration.GetConfigId()`.  

## Extension Helpers

| Class | Key Methods |
|-------|--------------|
| `NagiosExtensions` | `Filter`, `ToPerformanceViews`, `ToPerformanceRawViews`, `GetPerfValues`, `PerfDataToDictionary`, `PerfDataToQueryString`, `ToConnectionString`. |
| `NetiqExtensions` | `GetConfigId` (lazy config), string‑based host extraction (commented out). |
| `HealthStateExtensions` (Nagios, Netiq, Scom) | `Filter`, `Except`, conversion to performance/health view types. |
| `NetiqDbExtensions` | `ToNetiqPerformanceDataViews`, `ToNetiqPerformanceDataView`, `GetNetiqLocalTime`, `InMaintainanceMode`, `GetJobStatus`. |
| `PerformanceExtensions` (Netiq) | `Filter`, `Except`. |

All extensions rely on `Foreshow.Helper` utilities (`IsNull`, `IsEmpty`, `StringFilter`, `Match`, `RegMatch`, `RegReplace`, `TryGetDouble`, etc.).

## Caching Strategy
* **Memory Cache** (`InMemoryCache`) stores query results with expiry set by `_nagiosConfiguration.CacheDatabaseTime` or `_netiqConfiguration.CacheDatabaseTime`.  
* **SQLite Cache** (`SqLiteCacheRepository`) provides persistent fallback for Nagios data; refreshed when `GetAllPerformanceData` is requested with `_dataChanged` flag.  
* Cache keys concatenate method name, filter JSON (`filters.ToJsonNullIgnore()`), and connection string to guarantee uniqueness.  

## Error Handling & Diagnostics
* Repository methods wrap DB calls in `try/catch`, log via `log4net` (`Logger.Error`, `Logger.DebugFormat`).  
* Exceptions transformed into `OperationStatus.CreateFromException` (Nagios) or added to `RepoOperationStatus`.  
* `DbConnectionStatus` probes `GetNagiosServiceData()` for quick health check.  

## Usage Patterns
```csharp
// Nagios service state
var nagiosRepo = new NagiosRepository(nagiosConfig);
var stateViews = nagiosRepo.GetServiceStateViews(new NagiosServiceStateFilter { HostAlias = "web01" });

// NetIQ health state (async)
var netiqRepo = new NetiqRepository(netiqConfig);
var healthViews = await netiqRepo.GetHealthStateDataViewsAsync(
    new List<NetiqHealthStateDataFilter> {
        new NetiqHealthStateDataFilter { MachineName = "db01" }
    });

// SCOM alerts
var scomRepo = new ScomRepository(scomConfig);
var alerts = await scomRepo.GetAllAlertDataViewsFromDbAsync();
```

## Integration Points
* **Connector API**: higher‑level services consume repository interfaces to expose REST/GraphQL endpoints.  
* **Configuration Service**: watches property changes (`PropertyChanged`) to trigger connection updates.  
* **Metrics & Monitoring**: `RepoOperationStatus` aggregates query counts & timings for telemetry dashboards.  

---