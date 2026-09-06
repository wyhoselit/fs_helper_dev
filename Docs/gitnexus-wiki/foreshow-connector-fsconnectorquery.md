# Foreshow.Connector — FsConnectorQuery

# Foreshow.Connector — FsConnectorQuery Module Documentation

## Overview

FsConnectorQuery is a SQL Server query and data access layer within the Foreshow.Connector project. It provides structured SQL queries and data retrieval mechanisms for monitoring, performance, and event data from SQL Server databases. The module supports both direct SQL execution and cached data access patterns.

## Architecture

The module is organized as an SSMS solution containing three sub-projects:

- **NetIQQuery** - Core monitoring and performance data queries
- **ScomQuery** - System Center Operations Manager integration queries  
- **StatusQuery** - Status and health state queries

```
FsConnectorQuery/
├── FsConnectorQuery.ssmssln          # Solution file
├── NetIQQuery/
│   ├── NetIQQuery.ssmssqlproj        # Project file
│   ├── Api.Alert.sql                 # Alert data queries
│   ├── Api.Performance.sql           # Performance data queries
│   ├── ObjectProp.sql                # Object property view
│   ├── ObjectStatusBitwise.sql       # Status bit operations
│   ├── Performance.sql               # Performance data retrieval
│   ├── PerformanceGauge.sql          # Performance gauge calculations
│   ├── PortalMasterEventSummary.sql  # Event summary view
│   ├── PortalSeverityEventSummary.sql # Severity summary view
│   ├── VDailyAverageData.sql         # Daily average view
│   ├── VMonthlyAverageData.sql       # Monthly average view
│   └── netiqWeb/                     # Web components
│       ├── AMChart.asp               # Chart rendering
│       ├── AMChartFrame.asp          # Chart frame
│       ├── AMReportsDefault.asp      # Report viewer
│       ├── About.asp                 # About page
│       ├── AutoLogin.asp             # Auto-login handler
│       └── CachedRecordset.inc       # Data caching functions
├── ScomQuery/
│   └── ScomQuery.ssmssqlproj         # SCOM project
└── StatusQuery/
    └── StatusQuery.ssmssqlproj       # Status project
```

## Key Components

### SQL Server Connections

The module defines multiple SQL Server connections in `NetIQQuery.ssmssqlproj`:

| Connection Name | Server | Database | Authentication |
|----------------|--------|----------|----------------|
| 10.2.10.13:dashboard | 10.2.10.13 | master | SQL |
| 10.2.10.20:dashboard | 10.2.10.20 | (default) | SQL |
| 10.2.10.20:sa | 10.2.10.20 | (default) | SQL |
| W7DEV2013:dashboard | W7DEV2013 | (default) | SQL |
| W7DEV2013:RD-VS2015\slowhand | W7DEV2013 | (default) | Windows |

### Data Access Patterns

The `CachedRecordset.inc` file implements a caching layer with multiple modes:

```vbscript
' Caching modes
CACHING_MODE_ADO_DIRECT       = 0  ' Direct ADO access
CACHING_MODE_ADO_CACHED       = 1  ' Cached ADO
CACHING_MODE_NETIQOLE_DIRECT  = 2  ' Direct NetIQ OLE
CACHING_MODE_NETIQOLE_CACHED  = 3  ' Cached NetIQ OLE
```

Key functions:
- `GetRecordset()` - Main entry point for data retrieval
- `GetCachedRecordset()` - Retrieves cached data when available
- `GetUncachedRecordset()` - Direct database query
- `GetUncachedRecordsetWithRetry()` - Query with retry logic
- `saveRecordset()` - Persists recordset to session cache

### SQL Query Files

#### NetIQQuery/Api.Alert.sql
Retrieves alert data from `dbo.fn_AlertView` function with language filtering (ENU/CHT). Uses OUTER APPLY pattern to get complete alert records with language-specific data.

#### NetIQQuery/Api.Performance.sql
Queries performance data from `vDataHeader` view, joining with `DataHeader`, `Job`, and `Object` tables. Filters for valid data (status=0, LastVal >= 0) and applies timezone conversion.

#### NetIQQuery/ObjectProp.sql
Creates `dbo.ObjectProp` view that consolidates object properties from multiple value tables (Int, String, Float, Datetime) into a unified format with type information.

#### NetIQQuery/PerformanceGauge.sql
Calculates performance statistics (avg, max, min) from performance data using table variables for intermediate results.

#### NetIQQuery/PortalMasterEventSummary.sql
Creates view summarizing events by root server object, counting open/acknowledged/closed events based on status bits.

#### NetIQQuery/PortalSeverityEventSummary.sql
Creates view grouping events by severity level for portal display.

#### NetIQQuery/VDailyAverageData.sql
Creates view aggregating hourly data to daily averages with month/year partitioning.

#### NetIQQuery/VMonthlyAverageData.sql
Creates view aggregating daily data to monthly averages.

## Web Components

### AMChart.asp
ASP page for rendering charts using DAMChartHost ActiveX control. Key features:
- Repository configuration via session variables
- XML data islands for chart data
- Multiple fetch methods (AMChartFetchData, AMChartFetchData2-4)
- Encryption key handling
- Blob storage/retrieval for chart state

### CachedRecordset.inc
VBScript library providing:
- Session-based recordset caching
- XML serialization/deserialization
- Tab ID constants for cache categorization
- Connection to NetIQ OLE automation objects

## Data Flow

1. **Query Execution**: SQL files execute against configured connections
2. **Data Retrieval**: `GetRecordset()` determines caching mode and retrieves data
3. **Caching**: Results stored in session variables as XML
4. **Web Display**: ASP pages consume cached data for rendering

## Integration Points

The module integrates with:
- **Foreshow.Connector** - Main connector framework
- **NetIQ AppManager** - Via OLE automation objects
- **SQL Server** - Direct database access
- **Web Browser** - Via ASP pages and ActiveX controls

## Configuration

Key session variables used:
- `CurrentQDB_MachineName` - Database server name
- `CurrentQDB_RuntimeDatabase` - Database name
- `QDB_RuntimeUserName` - Database user
- `QDB_RuntimePassword` - Database password
- `NTAuthentication` - Authentication mode flag

## Usage Example

```vbscript
' Retrieve event data with caching
Dim rsEvents
Set rsEvents = GetRecordset("SELECT * FROM dbo.Event", "EventCache", TABID_EVENT)

' Retrieve performance data
Dim rsPerf
Set rsPerf = GetRecordset("SELECT * FROM DataHeader WHERE Status=0", "PerfCache", TABID_DATAHEADER)
```

## Notes

- Default caching mode is `CACHING_MODE_NETIQOLE_DIRECT`
- Encryption key retrieval requires special handling in `GetUncachedRecordsetForEncryptionKey()`
- Timezone conversion applied: `ModificationTime + 28800` (8 hours for UTC+8)
- Status bit operations use hexadecimal masks (e.g., `0x08000000` for maintenance mode)