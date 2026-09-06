# Status Monitoring

# Status Monitoring Module

Status Monitoring module: collect, store, manage, and simulate status data and events. Used for industrial/process monitoring, logging, and analytics. Core: data models, repository for DB access, configuration, simulation, and utility extensions.

---

## Purpose

- Store time-series status data (values, quality, timestamps) and events.
- Support querying, insertion, deduplication, and grooming (cleanup) of status data.
- Simulate data for testing and development.
- Provide flexible configuration for DB and profile definitions.

---

## Main Components

### Data Models (`Foreshow.Helper.Status.Model`)

- **DataEntry**: Main status data record. Fields: Id, Value, ItemPath, TimeStamp, Quality, Name, Area, ProfileName, DataSourceName, QualityType.
- **EventEntry**: Event log record. Fields: Id, ActiveTime, Severity, AckTime, AckRequired, Message, Comment, TimeStamp, ActorId, Quality, Name, Area, ProfileName, DataSourceName, ItemPath, EventType.
- **QualityType, SeverityType, EventType**: Lookup tables for quality, severity, event types.
- **ActivityLoggerVersion**: Tracks logger versioning.
- **ProfileDefinition, DataItemInfo, ParameterInfo**: Profile and parameter metadata, XML-serializable.
- **DataEntryItemInfo, DataEntryItemValue, DataEntryItemValues**: In-memory representations for simulation and transformation.

### Repository Layer

- **StatusRepository**: Main DB access class. Implements `IStatusRepository`. Handles CRUD for DataEntry, deduplication, grooming, and configuration.
- **StatusDbContext**: Entity Framework context. Maps models to DB tables.
- **StatusDataConfiguration**: EF configuration (SQL Azure strategy).
- **IStatusRepository**: Interface for repository operations.

### Configuration

- **StatusServerConfiguration**: Holds DB settings, calculation profile path, grooming period. Loads and parses profile definitions from XML.

### Extensions & Utilities

- **StatusRepositoryExtensions**: Data simulation, transformation, and aggregation helpers.
- **StatusServerConfigurationExtensions**: Profile definition to DataEntryItemInfo conversion, filtering, node ID extraction.
- **VirtualTreeExtensions**: WPF visual tree traversal (UI utility, not core to status logic).

---

## Data Flow

1. **Configuration**: `StatusServerConfiguration` loads DB settings and profile definitions (XML).
2. **Profile Parsing**: Profile definitions parsed to `DataEntryItemInfo` via `ToDataEntryItemInfo`.
3. **Data Simulation**: `SimulateDataEntryItemValues` generates fake data for testing.
4. **Data Insertion**: `DataEntryInsert` (in `StatusRepository`) bulk-inserts data, deduplicates, and triggers grooming.
5. **Querying**: Methods like `GetDataEntryById`, `GetDataEntriesByPath`, `GetDataEntriesByPathTime` fetch data.
6. **Deduplication**: `DataEntryDeleteDuplicate` removes redundant entries before insert.
7. **Grooming**: `DatabaseGrooming` deletes old data based on configured period.

---

## Key APIs

### Repository (`IStatusRepository`)

- `StatusServerConfiguration StatusServerConfiguration { get; }`
- `DataEntry GetDataEntryById(int id)`
- `OperationStatus DataEntryInsert(List<DataEntry> dataEntries)`
- `OperationStatus DataEntryDeleteByPathTime(string path, DateTime dateTime)`
- `List<DataEntry> GetDataEntriesByPath(string path)`
- `List<DataEntry> GetDataEntriesByPathTime(string path, DateTime dateTime)`
- `OperationStatus DataEntryDeleteDuplicate(List<DataEntry> dataEntries)`
- `OperationStatus DatabaseGrooming()`

### Simulation & Transformation

- `SimulateDataEntryItemValues(this ArrayOfProfileDefinition)`
- `SimulateDataEntryItemValues(this List<DataEntryItemInfo>)`
- `RandomDataEntryItemValue(this DataEntryItemInfo)`
- `ToDataEntryList(this List<DataEntryItemValue>)`
- `ToDataEntry(this DataEntryItemValue)`

### Profile/Info Utilities

- `ToDataEntryItemInfo(this ArrayOfProfileDefinition)`
- `ToDataEntryItemInfo(this IList<ProfileDefinition>)`
- `Filter(this IList<DataEntryItemInfo>, DataEntryItemInfo filter)`
- `GetAllNodeIds(this IList<DataEntryItemInfo>)`

---

## Database Structure

- Tables: DataEntry, EventEntry, QualityType, SeverityType, EventType, ActivityLoggerVersion.
- Relationships: DataEntry.Quality → QualityType.Id (optional FK).
- All models mapped via `StatusDbContext`.

---

## Configuration

- `StatusServerConfiguration` constructed with either a `DbSetting` or connection string parts.
- Loads profile XML (relative or absolute path).
- `DbGroomingPeriod` controls old data cleanup.

---

## Data Simulation

- `SimulateDataEntryItemValues` creates random values for each profile item.
- Used for testing, not production.

---

## Error Handling

- All repository methods log errors via log4net.
- On exception, return `OperationStatus` with error details.

---

## Example: Data Insertion Flow

1. Call `DataEntryInsert(List<DataEntry>)`.
2. Deduplicate entries (`DataEntryDeleteDuplicate`).
3. Bulk insert via EF BulkInsert.
4. Save changes, commit transaction.
5. Trigger `DatabaseGrooming` to purge old data.

---

## Example: Query Data

- By ID: `GetDataEntryById(int id)`
- By path: `GetDataEntriesByPath(string path)`
- By path and time: `GetDataEntriesByPathTime(string path, DateTime dateTime)`

---

## Example: Profile Parsing

- Load XML profile via `StatusServerConfiguration.ProfileDefinitions`.
- Convert to `List<DataEntryItemInfo>` via `ToDataEntryItemInfo`.

---

## Mermaid: High-Level Data Flow

```mermaid
flowchart TD
    subgraph Config
        A[StatusServerConfiguration]
        B[ProfileDefinition XML]
    end
    subgraph Repo
        C[StatusRepository]
        D[StatusDbContext]
    end
    subgraph Model
        E[DataEntry]
        F[EventEntry]
    end
    A --loads--> B
    A --provides--> C
    C --uses--> D
    D --maps--> E
    D --maps--> F
    C --inserts_queries["inserts/queries"]--> E
    C --inserts_queries["inserts/queries"]--> F
```

---

## Integration Points

- Used by: FET/RawAsyncEngine, tests, and other helpers.
- Consumed via `IStatusRepository` interface.
- Profile XML and DB settings must be provided/configured.

---

## Notes

- Bulk insert uses `EntityFramework.BulkInsert.Extensions`.
- No migrations/initializers: DB schema must exist.
- All string fields default to non-Unicode for storage efficiency.
- DataEntry deduplication and grooming are automatic on insert.

---

## Extending/Contributing

- Add new data fields: update models and `StatusDbContext`.
- Add new simulation logic: extend `StatusRepositoryExtensions`.
- Change grooming: adjust `DbGroomingPeriod` in config.
- Add new queries: extend `IStatusRepository` and `StatusRepository`.

---

## Security

- No direct input validation: caller must sanitize inputs.
- DB credentials handled via `DbSetting` — do not hardcode secrets.

---

## Testing

- All core flows covered by integration tests in `Status.Tests`.
- Simulated data supports test scenarios without real DB writes.

---

## Summary

Status Monitoring module: robust, extensible, DB-backed status/event storage with simulation and profile-driven configuration. Use repository for all data access. Extend via models and extension methods. Keep configuration and DB schema in sync.