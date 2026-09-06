# Foreshow.Connector — FsConnectorQuery

# FsConnectorQuery

Module provide SQL data access for NetIQ AppManager and SCOM. Contain SSMS solution, SQL views, and ASP middleware for data retrieval and caching.

## Project Structure

*   **NetIQQuery**: SQL scripts for NetIQ AppManager QDB. Extract performance, event, and object data.
*   **ScomQuery**: Queries for System Center Operations Manager integration.
*   **StatusQuery**: Health state and attribute value checks.
*   **FunctionTestQuery**: Network availability and latency test scripts.

## Data Flow

```mermaid
graph LR
    DB[(QDB/SCOM DB)] --> Views[SQL Views]
    Views --> ASP[ASP Middleware]
    ASP --> Cache[CachedRecordset.inc]
    Cache --> UI[JS Frontend]
```

## Key Components

### SQL Views (NetIQ)

*   **ObjectProp**: Unify computer properties. Join `MProperty` with type-specific value tables (`MPropertyValueInt`, `MPropertyValueString`, etc.). Filter hidden/deleted properties via `Status` bitmask.
*   **PortalMasterEventSummary**: Aggregate event counts (`TotOpenEvent`, `TotAckedEvent`, `TotClosedEvent`) per machine. Use `ViewServerObject` to filter by `SrvObjID`.
*   **vDataHeader**: Primary performance metadata source. Link `DataHeader`, `Job`, and `Object` tables.
*   **VDailyAverageData / VMonthlyAverageData**: Roll up hourly performance metrics into daily/monthly averages using `FLOOR(Time / 86400)`.

### Middleware (ASP/VBScript)

#### CachedRecordset.inc
Manage data persistence to reduce DB load.
*   **g_cachingMode**: Set to `CACHING_MODE_NETIQOLE_DIRECT`.
*   **GetModTime(nTabID)**: Check `dbo.GetModTime` or `ins_upt`/`del` timestamps. Determine if cached data stale.
*   **GetCachedRecordset**: Retrieve XML-persisted recordsets from `Session`. If stale, execute `GetUncachedRecordset` and update cache.
*   **GetEventFilterString**: Build bitwise filter for event status (Open: `0`, Ack: `1`, Closed: `2`). Handle `EVENT_COMMENT_EXIST` flag (`0x80000000`).

#### AMChart.asp
Bridge for data visualization.
*   **xor_str(to_enc)**: Simple XOR cipher (key `6`) for query string obfuscation.
*   **AMChartSubmitBlob**: POST XML data to `ProcessCharts-Remote.asp`.
*   **DAMChartHost1**: ActiveX control for rendering chart data.

## Implementation Details

### Bitwise Status Filtering
Module rely heavy on bitwise logic for object state:
*   `Status & 0x08000000`: Check if object in maintenance mode or deleted.
*   `Status & 0x40`: Check specific object flags in `NetIQQuery/Api.Performance.sql`.

### Performance Query Pattern
`NetIQQuery/Performance.sql` use `DATEADD` to convert Unix timestamps to `smalldatetime`:
```sql
CAST(DATEADD(s, ModificationTime + 28800, '1970-01-01 00:00:00') AS smalldatetime)
```
*Note: `28800` offset for UTC+8.*

### Security
`Api.Alert.sql` use `OUTER APPLY` with `DISTINCT` to fetch localized alert strings (`LanguageCode IN ('ENU', 'CHT')`). Prevent duplicate alert IDs in result sets.

→ skipped: SCOM specific view definitions, add when SCOM DB schema available.