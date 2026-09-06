# Foreshow.Helper — Foreshow.Helper-FSHelper.FET

# Foreshow.Helper.FET

## Purpose
`Foreshow.Helper.FET` ingest, parse, cache, and aggregate high-volume network telemetry files (Traffic logs, LogStatus reports, Socket Counts, and SNMP Socket Traps). It provide repository layer over raw disk log files using index files, state machine transitions, background parsing tasks, and in-memory caches.

---

## Architecture Flow

```mermaid
graph TD
    A[Log Files on Disk] --> B[LogFileConfiguration]
    B --> C[RawAsyncEngine]
    C --> D[Domain Engines: Traffic / LogStatus / SocketTrap]
    D --> E[InMemoryCache]
    E --> F[Repositories: ITraffic / ILogStatus / IFetSocket*]
    F --> G[Caller / Consumers]
    C --> H[Index & History Folders]
    C --> I[StatusDbContext / DB Sync]
```

---

## Key Components

### 1. Configuration & File Lifecycle
* **`LogFileConfiguration`**: Define directory paths (`LogFolder`, `CacheFolder`, `HistoryFolder`, `BackupFolder`), file extensions, delimiter rules, and indexing strategy (`LogFormatType.Overwrite` vs append).
* **`LogFileConfigurationExtensions`**: Manage file lock state machine:
  * `LogProcessState`: `Add` $\to$ `Lock` $\to$ `Success` $\to$ `Saved`.
  * Manage `.index` JSON files via `GetIndexFile()`, `AddOrUpdateCurrentFile()`, and `SaveIndexFile()`.
  * Lifecycle cleanup routines: `CleanHistory()`, `CleanLogBackup()`, `CleanCache()`, `PurgeOlderFiles()`.

### 2. Processing Engines
* **`RawAsyncEngine`**: Base engine handling async disk I/O and CSV mapping:
  * `ParseCsvRawData<T>()`: Stream parse log files into strongly typed entities using `IFileHelper`.
  * `ParseRawLogDataAsync<T>()`: Parse log files concurrently into memory tasks.
  * `ParseLogSaveHistoryAsync<T>()`: Parse logs and commit to historical stores/`StatusDbContext`.
  * `GetNodes<T>()`: Load typed log snapshots (`LogHistory`).
* **`TrafficEngine`**: Encapsulate raw `TrafficNode` record processing and grouping logic.
* **`LogStatusEngine`**: Process system status logs into `LogStatusNodes`.
* **`FetSocketTrapEngine`**: Parse SNMP trap alerts into `FetSocketTraps`.

### 3. Repositories & Data Models
* **`TrafficRepository` (`ITrafficRepository`)**:
  * Query nodes and groups: `GetTrafficNodes()`, `GetTrafficNodeSingle()`, `GetTrafficGroupIdList()`, `GetTrafficGroupSummary()`.
  * Support filtering via `TrafficFilter` (e.g., `GroupId`, `NetworkNodeId`).
  * Grouping models: `TrafficGroupIdListView`, `TrafficGroupView`.
* **`LogStatusRepository` (`ILogStatusRepository`)**:
  * Query status records: `GetAllLogStatusNodes()`, `GetTypeGroup()`, `GetTypeStatusGroup()`, `GetTypeDescription2Group()`.
  * Support filtering via `LogStatusFilter` (`LogType`, `HostName`, `Description2`).
* **`FetSocketTrapRepository` & `FetSocketCountRepository`**:
  * Ingest network socket traps and connection counters.
  * Query by `FetSocketTrapFilter` with support for `DoubleRange` severities (`SeverityRange = DoubleRange.Range(3, null)`).
  * Grouping queries: `GetNodeAlertGroup()`, `GetInitialColGroup()`.

---

## Common Usage Patterns

### Ingest and Query Traffic Data
```csharp
var config = LogFileConfiguration.LogFolderSet(@"SampleLog\Traffic");
ITrafficRepository repo = new TrafficRepository(config);

// Fetch specific node
var node = repo.GetTrafficNodeSingle("FKHPE.JRT001_If<13>");

// Filter group summaries
var filter = new TrafficFilter { GroupId = "FKHPE.JRT" };
List<TrafficGroupView> summaries = repo.GetTrafficGroupSummary(filter);
```

### Ingest and Filter Socket Traps
```csharp
var config = new LogFileConfiguration
{
    LogFolder = @"SampleLog\FetSocketTrap",
    LogFileFilter = new List<string> { ".log" },
    Delimiter = ";",
    HasHeaderRecord = false,
    CachePeriod = TimeSpan.FromMinutes(30)
};

var repo = new FetSocketTrapRepository(config);
repo.UpdateRawLog();

var filter = new FetSocketTrapFilter 
{ 
    AlertGroup = "Generic Link Status",
    SeverityRange = DoubleRange.Range(3, 5) 
};
var traps = repo.GetAllSocketTraps(filter);
```

### Manual Async Sync
```csharp
var repo = new TrafficRepository(config);
repo.Configuration.UpdateLogOnCall = true; // Auto-trigger on query
// Or manually execute background tasks:
await repo.UpdateTrafficLogsAsync();
```

---

## Dependencies & Integration Points
* **`Foreshow.Helper`**: Use `FileHelper` / `IFileHelper` for I/O and lock checking; use `InMemoryCache` for repository entity caching; use `OperationStatus` for structured error reporting.
* **`Foreshow.Helper.Model`**: Use `DateRange`, `DoubleRange`, and JSON serialization extensions (`ReadJsonFile`, `WriteJsonFile`, `ToJson`).
* **`Foreshow.Helper.Status.Model`**: Integrate configuration models with `StatusServerConfiguration` and EF `StatusDbContext`.