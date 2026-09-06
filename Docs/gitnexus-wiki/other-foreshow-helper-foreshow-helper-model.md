# Other — Foreshow.Helper-Foreshow.Helper.Model

# Foreshow.Helper.Model

Core model library for Foreshow ecosystem. Provides shared data structures, range types, statistical analysis, operation status handling, and SCOM integration models.

## Purpose

Centralized model definitions used across:
- API modules (configuration, ELK, dashboard)
- Connector modules (NetIQ, SiteScope, Nagios, TWM)
- SCOM repository layer
- FET log processing
- Traffic analysis
- Status repository

## Key Components

### Range Types

**`IRange<T>`** — Generic range interface with inclusion, intersection, overlap operations.

**`DateRange`** — Nullable DateTime range. Implements `IRange<DateTime?>`.
- Factory methods: `Range(start, end)`, `StartFrom(start)`, `EndTo(end)`
- `Includes(value)`, `Includes(range)`, `GetIntersection(range1, range2)`, `Overlap(range1, range2)`
- `RangeTimeSpan` property returns `End - Start` or `TimeSpan.MaxValue`
- Used by: `AnalysisValue.TimeRange`, `TrafficNodes`, `FetSocketCounts`, `FsConnectorStateView`

**`DoubleRange`** — Nullable double range. Implements `IRange<double?>`.
- Auto-swaps start/end if reversed in constructor
- Same operations as `DateRange`
- Used by: `TrafficFilter.GetHashCode`, socket trap severity ranges

### Statistical Analysis

**`AnalysisValue`** — Aggregated statistical metrics.
```csharp
CompleteCase, SampleCount (uint)
Min, Max, Avg, Sum, Mean, StandardDeviation, Median
FirstQuartile, ThirdQuartile
InterQuartileRange => ThirdQuartile - FirstQuartile
Range => Max - Min
TimeRange (DateRange)
```
Used by: `TopNAnalysisView`, `TopNGroupAnalysisView`, `TrafficExtensions.GetSummaryAnalysis`

### Operation Status

**`OperationStatus`** — Standardized result wrapper with error capture.
```csharp
Status (bool), RecordsAffected (int), Message (string)
OperationID (object), Data (object)
ExceptionMessage, ExceptionStackTrace, ExceptionInnerMessage, ExceptionInnerStackTrace
```
Static factory: `CreateFromException(message, Exception)` — captures full exception chain.
Used extensively across repositories and modules for consistent error handling.

### Database Settings

Two `DBSetting` classes exist (namespace collision):
- `Foreshow.Helper.Model.DBSetting` — simple POCO with `LoginType` enum (WindowsUser, SqlLogin, WebForm, None)
- `Foreshow.Helper.Model.DB.DBSetting` — richer with `LoginType` enum (WindowsUser=10, SqlLogin=20, WebForm=30, None=40) plus `LoginTypeName`/`SqlAuthTypeName` structs for UI binding

### SCOM Models

Namespace: `Foreshow.Helper.Model.SCOM`

| Class | Purpose |
|-------|---------|
| `SCOMMonitoringObject` | Base monitoring object with Id, DisplayName, FullName, Name, Path + formatted display helpers |
| `HealthStateView` | Extends `SCOMMonitoringObject` with availability, health state, maintenance mode, hierarchy |
| `HealthStateList` | Aggregates `HealthStateView` items; provides grouping by `SCOMHealthState`, top-N queries |
| `HealthStateGroup` | Count per `SCOMHealthState` |
| `SCOMHealthState` / `HealthState` | Enums: Uninitialized=0, Success=1, Warning=2, Error=3 (XML serializable) |
| `SCOMManagementServer` | Connection info: Server, Domain, Username, Password, SecurePassword |
| `SCOMMPClass` | Static class with 80+ SCOM management pack class name constants (System.Entity, Microsoft.Windows.Computer, etc.) |
| `AlertView`, `PerformanceView` | Minimal placeholder classes (Id only) |

### Other Models

- **`CacheInformation`** — DataId, CacheType, Message, CacheToDateTime
- **`LabeledString`** — Label, Count, Members (List<string>) for traffic node labeling
- **`JsonFormatting`**, **`JsonNullValueHandling`** — Newtonsoft.Json-compatible enums
- **`ManagementServer`** — Alternative SCOM connection model (Server, Domain, Username, SecureString Password)

## Usage Patterns

### Range Operations
```csharp
var range = DateRange.Range(start, end);
var intersection = range.GetIntersection(range1, range2);
bool overlaps = range.Overlap(range1, range2);
bool includes = range.Includes(someDate);
```

### Error Handling
```csharp
try { /* operation */ }
catch (Exception ex) {
    return OperationStatus.CreateFromException("Context message", ex);
}
```

### SCOM Health Aggregation
```csharp
var list = new HealthStateList("group", views);
var groups = list.HealthStateGroups; // grouped by state, ordered desc
var critical = list.HealthStateViewsTop(SCOMHealthState.Error, 10);
```

## Dependencies

- **log4net 2.0.8** — logging in `OperationStatus.DebugPrint()`
- **System.ComponentModel.DataAnnotations** — `[Key]` attribute on monitoring objects
- Target: .NET Framework 4.5.2
- Signed assembly (FSDeveloperSigned.snk)

## Call Graph Highlights

```
OperationStatus.CreateFromException → OperationStatus (constructor)
    ↑ Called by: ApiConfigurationModule, NetiqModule, SitescopeModule, 
                 ApiElkConfigModule, TwmModule, NagiosRepository, 
                 ScomRepository, StatusRepository, LogFileConfigurationExtensions

DateRange.StartFrom/EndTo/Range → DateRange
    ↑ Called by: TrafficExtensions, TrafficNodes, FetSocketCounts, 
                 FsConnectorStateView, DateRangeTests

AnalysisValue → DateRange (TimeRange property)
    ↑ Used by: TopNAnalysisView, TopNGroupAnalysisView, TrafficExtensions

HealthStateList → HealthStateGroup (via LINQ GroupBy)
```

## File Structure

```
Foreshow.Helper.Model/
├── AnalysisValue.cs
├── CacheInformation.cs
├── DateRange.cs
├── DoubleRange.cs
├── IRange.cs
├── IDouble.cs (empty)
├── JsonFormatting.cs
├── LabeledString.cs
├── OperationStatus.cs
├── DBSetting.cs
├── DB/DBSetting.cs
├── SCOM/
│   ├── AlertView.cs
│   ├── HealthState.cs
│   ├── HealthStateGroup.cs
│   ├── HealthStateList.cs
│   ├── HealthStateView.cs
│   ├── ManagementServer.cs
│   ├── MonitoringObject.cs
│   ├── PerformanceView.cs
│   ├── SCOMHealthState.cs
│   ├── SCOMMPClass.cs
│   ├── SCOMManagementServer.cs
│   └── SCOMMonitoringObject.cs
└── Properties/
    ├── AssemblyInfo.cs
    └── Version.cs
```

## Notes

- Duplicate `DBSetting` in root and `DB` namespace — verify which is used where
- `IDouble.cs` is empty — likely placeholder
- `SCOMMPClass` is a large constant holder; consider code generation if MP versions change
- `OperationStatus` uses `log4net` directly; ensure `FSHelper.Log.config` exists at runtime
- Assembly version in `AssemblyInfo.cs` (1.2017.17284.0409) differs from `Version.cs` (1.0.60728.404)