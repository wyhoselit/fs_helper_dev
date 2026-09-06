# Foreshow.Helper — Foreshow.Helper-FSHelper.Status

# Foreshow.Helper.Status Module Documentation

## Purpose
Manage status, telemetry data, and event logging for monitoring pipelines. Handle XML profile ingestion, database persistence via Entity Framework 6, data grooming, and UI visual tree utilities.

---

## Architecture Overview

```mermaid
graph TD
    XML[Calculation Profile XML] --> SSConfig[StatusServerConfiguration]
    SSConfig --> Ext[StatusServerConfigurationExtensions]
    Ext --> DII[DataEntryItemInfo / DataEntryItemValue]
    DII --> RExt[StatusRepositoryExtensions]
    RExt --> DE[DataEntry Entities]
    DE --> Repo[StatusRepository]
    Repo --> Ctx[StatusDbContext]
    Ctx --> DB[(SQL Server / ActivityLogger)]
```

---

## Assembly Breakdown

Module contains three main sub-projects:
1. `Foreshow.Helper.Status.Model` (`.NET 4.5`): Domain models, XML serialization contracts, and configuration schemas.
2. `Foreshow.Helper.Status.Repository` (`.NET 4.5`): EF6 data layer, bulk operations, and status query/grooming logic.
3. `Foreshow.Helper.Status` (`.NET 4.5`): UI helper utilities (WPF VisualTree extensions).

---

## Data Models & Schema Configuration

### XML Definition Models (`Foreshow.Helper.Status.Model`)
* **`ArrayOfProfileDefinition`**: Root container for XML-based calculation profile definitions (`[XmlRoot("ArrayOfProfileDefinition")]`).
* **`ProfileDefinition`**: Profile metadata (`Name`, `UpdateRate`) and collection of `DataItemInfo`.
* **`DataItemInfo`**: Target execution metadata (`ItemName`, `AssemblyName`, `ClassName`, `MethodName`) mapped to parameters (`List<ParameterInfo>`).
* **`ParameterInfo`**: Holds parameter configuration (`DataSource`, `IsParams`, `Value`).

### Runtime Data Wrappers
* **`DataEntryItemInfo`**: Flat representation of XML configuration. Handles path splitting:
  * `DataValueArray`: Splits `DataValue` by `\`.
  * `GetDataType`: Returns last segment of `DataValueArray`.
  * `GetNodeId`: Returns `Length - 3` segment of `DataValueArray`.
* **`DataEntryItemValue`**: Subclasses `DataEntryItemInfo`. Adds runtime fields: `Value`, `TimeStamp`, `Area`.
* **`DataEntryItemValues`**: Strongly-typed list collection `List<DataEntryItemValue>`.

### Database Entities (`StatusDbContext`)
* **`DataEntry`** (Table: `DataEntry`): Core telemetry metric row (`Value`, `ItemPath`, `TimeStamp`, `Quality`, `Area`, `ProfileName`, `DataSourceName`). Foreign key `Quality` references `QualityType`.
* **`EventEntry`** (Table: `EventEntry`): Alarm/system events (`ActiveTime`, `AckTime`, `Severity`, `Message`, `ActorId`, `EventType`).
* **`EventType`** (Table: `EventType`): Static lookup table for event types.
* **`QualityType`** (Table: `QualityType`): OPC/telemetry quality state mapping (e.g., `0` for BAD, `192` for GOOD).
* **`SeverityType`** (Table: `SeverityType`): Event severity levels.
* **`ActivityLoggerVersion`** (Table: `ActivityLoggerVersion`): Schema version tracking via composite key `(Version, Date)`.

---

## Repository Layer (`Foreshow.Helper.Status.Repository`)

### Configuration & Context
* **`StatusServerConfiguration`**:
  * Loads XML profile file path via `ProfileDefinitions` property. Falls back to assembly folder if path not rooted.
  * Holds target database settings via `DbSetting`.
  * Tracks retention policy via `DbGroomingPeriod` (`TimeSpan`).
* **`StatusDbContext`**:
  * Entity Framework 6 context.
  * Disables database migrations initializer (`Database.SetInitializer<StatusDbContext>(null)`).
  * Enforces ANSI string encoding (`IsUnicode(false)`) across VARCHAR columns via `OnModelCreating`.
* **`StatusDataConfiguration`**: Uses `SqlAzureExecutionStrategy` for SQL connection resilience.

### Core Interface (`IStatusRepository`) & Implementation (`StatusRepository`)
Inherits from `RepositoryBase<StatusDbContext>`.

* **`DataEntryInsert(List<DataEntry> dataEntries)`**:
  1. Calls `DataEntryDeleteDuplicate(dataEntries)` to purge existing records matching target paths and timestamps.
  2. Uses `EntityFramework.BulkInsert` inside a `TransactionScope` for batch writes.
  3. Executes `DatabaseGrooming()` to delete records older than `StatusServerConfiguration.DbGroomingPeriod`.
* **`DataEntryDeleteByPathTime(string path, DateTime dateTime)`**: Removes `DataEntry` records where `ItemPath == path` and timestamp is within ±1 minute (`DbFunctions.DiffMinutes < 1`).
* **`DataEntryDeleteDuplicate(List<DataEntry> dataEntries)`**: Groups input by timestamp, path, and data source, deleting existing DB records within a ±1 minute boundary.
* **`DatabaseGrooming()`**: Deletes `DataEntry` rows where timestamp age exceeds `DbGroomingPeriod.TotalMinutes`.
* **`GetDataEntriesByPath(string path)`**: Fetches all telemetry for exact path string.
* **`GetDataEntriesByPathTime(string path, DateTime dateTime)`**: Fetches entries matching path within ±1 minute window.

---

## Extension Helpers

### `StatusRepositoryExtensions`
* **`SimulateDataEntryItemValues`**: Generates test/mock data values for profile definitions.
* **`ToDataEntryList(this List<DataEntryItemValue> dataEntryItemValues)`**: Groups items by `(DataSource, ProfileName, ItemPath, MethodName)` and converts them to persisted `DataEntry` rows:
  * Computes value via `CalcValueByMethodName()`.
  * Computes quality via `GetValueQuailty()` (returns `0` if value empty or negative; otherwise `192`).
* **`CalcValueByMethodName(values, methodName)`**: If `methodName == "AddParams"`, sums positive numeric elements; otherwise returns `"NaN"`.

### `StatusServerConfigurationExtensions`
* **`ToDataEntryItemInfo`**: Flattens nested hierarchy `ProfileDefinition -> DataItems -> ParameterInfo` into `List<DataEntryItemInfo>`.
* **`Filter(dataEntryItemInfos, filter)`**: Case-insensitive substring matching against metadata fields.
* **`GetAllNodeIds`**: Extracts non-empty distinct OPC/system node IDs from item collections.

### `VirtualTreeExtensions` (`Foreshow.Helper.Status`)
* **`FindVisualChildren<T>(this DependencyObject depObj)`**: Recursive generator traversing WPF Visual Tree via `VisualTreeHelper` to extract controls of type `T`.

---

## Database Schema & Column Mapping Reference

| Entity | DB Table | Important Columns / Rules |
| :--- | :--- | :--- |
| `DataEntry` | `dbo.DataEntry` | `ItemPath` (750, ANSI), `Value` (200, ANSI), `Quality` (FK to `QualityType.Id`), `TimeStamp` |
| `EventEntry` | `dbo.EventEntry` | `Message` (ANSI), `ActorId` (100, ANSI), `ItemPath` (750, ANSI), `ActiveTime`, `AckTime` |
| `QualityType` | `dbo.QualityType` | `Id` (Manual Key), `Quality` (ANSI) |
| `SeverityType` | `dbo.SeverityType` | `Id` (Manual Key), `Severity` (ANSI) |
| `ActivityLoggerVersion` | `dbo.ActivityLoggerVersion` | Composite Key `(Version, Date)`, `Version` decimal precision `(18, 3)` |