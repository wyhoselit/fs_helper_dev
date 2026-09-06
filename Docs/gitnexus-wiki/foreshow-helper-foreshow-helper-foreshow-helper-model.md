# Foreshow.Helper — Foreshow.Helper-Foreshow.Helper.Model

Foreshow.Helper.Model defines core data structures for analytics, monitoring, and database operations. No logic. Only shapes.

---

### **Purpose**  
Hold data shapes used across Foreshow systems. No behavior. No side effects. Used by repositories, APIs, and views to pass state.

---

### **Key Components**

#### **AnalysisValue**  
Stats container for numeric datasets.  
- `CompleteCase`, `SampleCount` — count of valid/total samples  
- `Min`, `Max`, `Avg`, `Sum`, `Median`, `StdDev`, `Quartiles` — statistical metrics  
- `TimeRange` — when data was collected  
- `Range`, `InterQuartileRange` — computed from other fields  

Used by: `GetSummaryAnalysis` → `TopNAnalysisView`, `TopNGroupAnalysisView`

#### **DateRange**  
Nullable `DateTime?` range with overlap/intersection logic.  
- `Start`, `End` — nullable to support open-ended ranges  
- `Includes()`, `GetIntersection()`, `Overlap()` — range math  
- Static helpers: `StartFrom()`, `EndTo()`, `Range()`  

Used by: `TrafficNodes`, `FsDbPerformanceFilter`, `FetSocketTraps`, `FsConnectorStateView`

#### **DoubleRange**  
Nullable `double?` range. Same interface as `DateRange`.  
- Auto-sorts `Start`/`End` if inverted  
- Used for value thresholds, performance bounds  

Used by: `GetAllSocketTrapsTestSeverityRange`

#### **DBSetting**  
Database connection config.  
- `DataSource`, `Database`, `UserName`, `Password`  
- `Auth` enum: `WindowsUser`, `SqlLogin`, `WebForm`, `None`  

Duplicate defined in `DB/DBSetting.cs` — legacy conflict. Use one.

#### **OperationStatus**  
Result wrapper for operations.  
- `Status` — true/false  
- `Message`, `RecordsAffected`  
- `ExceptionMessage`, `ExceptionStackTrace` — full error capture  
- `CreateFromException()` — auto-wrap `Exception` into structured result  

Used by: `NagiosRepository`, `ScomRepository`, `StatusRepository`, `Api*Module` — everywhere error handling happens.

#### **CacheInformation**  
Simple cache metadata.  
- `DataId`, `CacheType`, `Message`, `CacheToDateTime`  

Used for cache invalidation tracking.

#### **LabeledString**  
Grouped string list.  
- `Label`, `Count`, `Members` — list of strings  

Used by: `LabelTrafficNodeSplit` — splits traffic paths into labeled buckets.

#### **SCOM Models**  
Wrapper types for System Center Operations Manager objects.  
- `SCOMHealthState`, `HealthStateView`, `SCOMMonitoringObject` — map SCOM’s `MonitoringBaseWithId`  
- `SCOMMPClass` — static strings for class names (`System.Computer`, `Microsoft.Windows.Computer`, etc.)  
- `SCOMManagementServer` — secure connection details  

Used by: `ScomRepository` to translate SCOM API responses.

#### **IRange<T>**  
Interface for range types.  
- `Start`, `End`, `Includes()`, `GetIntersection()`, `Overlap()`  
- Implemented by `DateRange`, `DoubleRange`  

No other types implement it. Overengineered. Could be removed.

#### **JsonFormatting, JsonNullValueHandling**  
Enums for JSON serialization options.  
- Unused in this module. Redundant. `Newtonsoft.Json` already has these.

---

### **Architecture**

```mermaid
graph TD
    A[AnalysisValue] --> B[TopNAnalysisView]
    A --> C[TrafficExtensions]
    D[DateRange] --> E[TrafficNodes]
    D --> F[FsDbPerformanceFilter]
    D --> G[FetSocketTraps]
    H[DoubleRange] --> I[FetSocketCounts]
    J[OperationStatus] --> K[NagiosRepository]
    J --> L[ScomRepository]
    J --> M[StatusRepository]
    J --> N[Api*Module]
    O[SCOMModels] --> P[ScomRepository]
    Q[LabeledString] --> R[TrafficExtensions]
```

---

### **Connections**

- **Incoming**:  
  - `AnalysisValue` ← `GetSummaryAnalysis` (TrafficExtensions)  
  - `DateRange` ← `TrafficNodes`, `FsDbPerformanceFilter`, `FetSocketTraps`  
  - `OperationStatus` ← `NagiosRepository`, `ScomRepository`, `StatusRepository`, all API modules  
  - `LabeledString` ← `LabelTrafficNodeSplit`  

- **Outgoing**:  
  - None. This module is a data sink. No external calls.

---

### **Problems**

- **DBSetting duplicated** — `DB/DBSetting.cs` and root `DBSetting.cs` are identical. Delete one.  
- **IRange<T>** — only two implementations. No value. Remove. Inline logic.  
- **JsonFormatting** — unused. Delete.  
- **SCOM models** — tightly coupled to Microsoft.EnterpriseManagement.Core.dll. No abstraction. Risky.  
- **Serializable attributes** — legacy. Not needed unless serialized to disk. Remove unless required.  
- **AssemblyInfo.Version.cs** — version string duplicated. Use `AssemblyInfo.cs` only.

---

### **Fixes**

```csharp
// Delete: Foreshow.Helper.Model.DB.DBSetting.cs
// Delete: Foreshow.Helper.Model.IRange.cs
// Delete: Foreshow.Helper.Model.JsonFormatting.cs
// Delete: Foreshow.Helper.Model.Properties.Version.cs
// Merge: DBSetting.cs into DB/DBSetting.cs
// Remove [Serializable] from all classes unless used with BinaryFormatter
```

---

### **Summary**

This module is a data dictionary.  
It exists to pass values between layers.  
No business logic. No dependencies.  
Minimal. Stable.  

**Do not add new types unless absolutely required.**  
Reuse `AnalysisValue`, `DateRange`, `OperationStatus` — they cover 95% of use cases.  

`ponytail: If you need a new model, ask: Can this be a Dictionary<string, object>?`