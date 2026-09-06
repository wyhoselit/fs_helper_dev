# Other — Foreshow.Helper-FSHelper.FET

# Foreshow.Helper.FET Module

A log processing and analysis library for network operations data, handling traffic logs, SNMP traps, socket metrics, and status records from CSV sources.

## Purpose

This module processes operational log files from network infrastructure, transforming raw CSV data into queryable domain models. It supports filtering, grouping, caching, and persistence of network telemetry including:

- Traffic performance data (CPU, memory, interface statistics)
- SNMP trap events
- Socket count metrics
- Status log entries

The library provides repository interfaces for each log type with pluggable storage backends and in-memory caching.

## Architecture

```mermaid
graph TB
    subgraph "Repository Layer"
        TR[TrafficRepository]
        LSR[LogStatusRepository]
        FSCR[FetSocketCountRepository]
        FSTR[FetSocketTrapRepository]
    end

    subgraph "Engine Layer"
        TE[TrafficEngine]
        LSE[LogStatusEngine]
        FSCE[FetSocketCountEngine]
        FSTE[FetSocketTrapEngine]
        RAE[RawAsyncEngine]
    end

    subgraph "Model Layer"
        TN[TrafficNodes]
        LSN[LogStatusNodes]
        FSC[FetSocketCounts]
        FST[FetSocketTraps]
        LFC[LogFileConfiguration]
    end

    subgraph "Infrastructure"
        CSV[CsvHelper Mapping]
        AM[AutoMapper Profiles]
        MEM[TrafficNodesMemory]
    end

    TR --> TE
    LSR --> LSE
    FSCR --> FSCE
    FSTR --> FSTE

    TE --> RAE
    LSE --> RAE

    TE --> TN
    LSE --> LSN
    FSCE --> FSC
    FSTE --> FST

    TE --> MEM
    CSV --> RAE
    AM --> LSN
    AM --> TN

    LFC --> TR
    LFC --> LSR
    LFC --> FSCR
    LFC --> FSTR
```

## Key Components

### LogFileConfiguration

Central configuration class defining paths, periods, and storage settings for log processing:

```csharp
var config = LogFileConfiguration.LogFolderSet(@"C:\Logs\Traffic");
config.CachePeriod = TimeSpan.FromHours(1);
config.HistorySavePeriod = TimeSpan.FromDays(7);
config.BackupSavePeriod = TimeSpan.FromHours(1);
```

Key properties:
- `LogFolder` - Root directory for log files
- `CacheFolder`, `HistoryFolder`, `BackupFolder`, `InCompleteFolder` - Subdirectories for processing stages
- `Delimiter`, `HasHeaderRecord` - CSV parsing settings
- `LogFileFilter` - File extensions to process (default: `.csv`)
- `StatusDbServer`, `StatusDatabase` - Optional database persistence settings

The configuration automatically creates folders on access and provides computed paths for index files.

### Repositories

Four repository interfaces provide data access:

| Repository | Model | Purpose |
|------------|-------|---------|
| `ITrafficRepository` | `TrafficNode` | Network traffic metrics (CPU, memory, PPS) |
| `ILogStatusRepository` | `LogStatusNode` | Status log entries with time ranges |
| `IFetSocketCountRepository` | `FetSocketCount` | Socket count time series |
| `IFetSocketTrapRepository` | `FetSocketTrap` | SNMP trap events |

Each repository supports filtered queries, grouping, and summary operations. The pattern is consistent:

```csharp
// Get filtered nodes
TrafficNodes nodes = trafficRepo.GetTrafficNodeSingle(filter);

// Get grouped summary
List<TrafficGroupView> groups = trafficRepo.GetTrafficGroupSummary(filter);

// Get ID list for a group
TrafficGroupIdListView ids = trafficRepo.GetTrafficGroupIdList(filter);
```

### Domain Models

#### TrafficNode

Core traffic metrics with statistical analysis:

```csharp
public class TrafficNode
{
    public string GroupId { get; set; }
    public DateTime TimeStamp { get; set; }
    public double CpuLoading { get; set; }
    public double MemoryLoading { get; set; }
    public double InterfaceInboundPPS { get; set; }
    public double InterfaceOutboundPPS { get; set; }
    public string Label { get; set; }  // JSON metadata
}
```

The `TrafficNodes` collection class provides `DateRange` aggregation and computed statistics through `Analysis` objects.

#### LogStatusNode

Time-ranged status entries:

```csharp
public class LogStatusNode
{
    public string Id { get; set; }
    public string LogType { get; set; }
    public string HostName { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string Status { get; set; }
    public DateRange DateRange { get; }  // Computed
}
```

#### FetSocketTrap

SNMP trap event records:

```csharp
public class FetSocketTrap
{
    public string Node { get; set; }
    public string AlertGroup { get; set; }
    public string AlertKey { get; set; }
    public string TrapName { get; set; }
    public int Severity { get; set; }
    public DateTime TimeStamp { get; set; }
    public DateTime? LastOccurrence { get; set; }
}
```

### Filters

Each domain type has a corresponding filter class supporting multi-value and range-based queries:

```csharp
// Traffic filter example
var filter = new TrafficFilter
{
    GroupId = "router-01",
    TimeStampRange = new DateRange(start, end),
    CpuLoadingRange = new DoubleRange(50.0, 100.0)
};

// LogStatus filter with multi-value support
var statusFilter = new LogStatusFilter
{
    LogType = "LinkDown LinkUp",  // Space-separated
    HostNames = new List<string> { "host1", "host2" }
};
```

Filters implement `IsEmpty()` to check if no constraints are applied.

### Engine Layer

Engines handle CSV parsing and transformation:

- `RawAsyncEngine` - Base async file processing with caching
- `TrafficEngine` - Traffic-specific CSV mapping and analysis
- `LogStatusEngine` - Status log processing with AutoMapper integration
- `FetSocketCountEngine`, `FetSocketTrapEngine` - Specialized processors

Engines use CsvHelper for parsing with mapping classes like `TrafficCsvMapping` and `LogStatusCsvMapping` defining column bindings.

### Memory Management

`TrafficNodesMemory` provides file-based persistence for processed nodes:

```csharp
var memory = new TrafficNodesMemory(cacheFolder);
memory.SaveMemory(nodes);
var cached = memory.GetMemory(fileName);
var allNodes = memory.GetNodes();
```

### Log Index System

`LogFileIndex` tracks processing state for each log file:

```csharp
public enum LogProcessState
{
    Uninitialized = 0,
    Success = 1,
    Add = 10,
    Lock = 20,
    Cached = 30,
    Saved = 40,
    Deleted = 50,
    Error = -1
}
```

Extension methods on `List<LogFileIndex>` manage state transitions:
- `Add(fileName)` - Register new file
- `UpdateCurrent(file, newName, state, message)` - Update state
- `GetCurrentIndex(fileName)` - Retrieve index entry
- `InsertOrUpdate(index)` - Add or update

### Analysis and Statistics

The `Analysis` class provides statistical computations:

```csharp
public class Analysis
{
    public double Min { get; set; }
    public double Max { get; set; }
    public double Avg { get; set; }
    public double Median { get; set; }
    public double StandardDeviation { get; set; }
    public double FirstQuartile { get; set; }
    public double ThirdQuartile { get; set; }
    public TimeRange TimeRange { get; set; }
}
```

Computed properties `Range` and `InterQuartileRange` derive from the quartile values.

## Dependencies

- **CsvHelper** (2.13.5.0) - CSV parsing
- **AutoMapper** (4.2.1) - Object mapping from raw formats
- **EntityFramework** (6.1.3) - Optional database persistence
- **Itenso.TimePeriod** (2.0.0) - Time range calculations
- **Newtonsoft.Json** (8.0.3) - JSON serialization for labels
- **log4net** (2.0.5) - Logging

## Project References

The module depends on:
- `Foreshow.Helper.Model` - Core domain types (`DateRange`, `DoubleRange`, extensions)
- `Foreshow.Helper` - Utility functions
- `Foreshow.Helper.Repository` - Repository abstractions
- `Foreshow.Helper.Status.Model` - Status server configuration
- `Foreshow.Helper.Status.Repository` - Status persistence

## Test Coverage

Test projects mirror the module structure:
- `FET.LogStatus.Tests` - LogStatus repository and grouping tests
- `FET.SocketTrap.Tests` - Socket trap tests
- `FET.TrafficLog.Tests` - Traffic node and grouping tests
- `Foreshow.Helpers.FET.Tests` - Engine and extension tests

Sample logs are embedded in test projects under `SampleLog\` folders.