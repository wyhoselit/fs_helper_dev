# Other — FsWebApp-Connector

# FsWebApp-Connector Module Documentation

## Purpose

The FsWebApp-Connector module provides a unified data access layer for multiple monitoring systems: Nagios, NetIQ, SCOM, SiteScope, and TWM. It abstracts the complexities of connecting to different monitoring databases and APIs, offering consistent interfaces for retrieving health states, performance metrics, and configuration data.

## Architecture Overview

```mermaid
graph TB
    subgraph "FsWebApp-Connector"
        subgraph "Monitoring Connectors"
            Nagios[FSHelper.Nagios]
            NetIQ[FsHelper.Netiq]
            SCOM[FSHelper.SCOM]
            SiteScope[FsHelper.SiteScope]
            TWM[FsHelper.Twm]
        end
        
        subgraph "Shared Infrastructure"
            Helper[Foreshow.Helper]
            Model[Foreshow.Helper.Model]
            Repository[Foreshow.Helper.Repository]
        end
    end
    
    subgraph "Data Sources"
        MySQL[(MySQL DB)]
        SQLite[(SQLite Cache)]
        SCOM_SDK[SCOM SDK]
        SS_API[SiteScope API]
    end
    
    Nagios --> MySQL
    Nagios --> SQLite
    NetIQ --> MySQL
    NetIQ --> SQLite
    SCOM --> SCOM_SDK
    SiteScope --> SS_API
    TWM --> SQLite
    
    Nagios --> Helper
    NetIQ --> Helper
    SCOM --> Helper
    SiteScope --> Helper
    TWM --> Helper
```

## Project Structure

The module follows a consistent pattern across all connectors:

| Connector | Model Project | Repository Project |
|-----------|---------------|-------------------|
| Nagios | `FSHelper.Nagios.Model` | `FSHelper.Nagios.Repository` |
| NetIQ | `FsHelper.Netiq.Model` | `FsHelper.Netiq.Repository` |
| SCOM | `FSHelper.Scom.Model` | `FSHelper.Scom.Repository` |
| SiteScope | `FsHelper.SiteScope.Model` | `FsHelper.SiteScope.Repository` |
| TWM | `FsHelper.Twm.Model` | `FsHelper.Twm.Repository` |

Each connector separates concerns into:
- **Model**: Data entities, configuration classes, and view models
- **Repository**: Database contexts, data access logic, and query implementations

## Key Components

### Configuration Pattern

All connectors use a configuration class that implements `INotifyPropertyChanged` for reactive updates:

```csharp
// Example: NagiosConfiguration
public class NagiosConfiguration
{
    public MysqlDbSetting Mysql { get; set; }
    public TimeSpan CacheDatabaseTime { get; set; }
    public string CacheFolder { get; set; }
    public string CacheFileName { get; set; }
    public virtual string NagiosCachePath { get; }
    public virtual string GetConfigId() { }
}
```

The `GetConfigId()` method generates a unique identifier for each configuration, used for cache key generation and connection identification.

### Database Settings

**Nagios** uses `MysqlDbSetting`:
```csharp
public class MysqlDbSetting
{
    public string Server { get; set; }
    public string Database { get; set; }
    public int Port { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public virtual bool IsComplete { get; }
}
```

**Other connectors** use the shared `DbSetting` from `Foreshow.Helper.Repository.Model`.

### Caching Strategy

All database-backed connectors implement a caching layer using SQLite:

1. Data is cached locally in `{CacheFolder}/{ConnectorName}-{Server}-{Port}-{Database}.db`
2. Default cache duration is 3 minutes (`CacheDatabaseTime`)
3. Cache invalidation occurs when configuration changes (via `PropertyChanged` events)

### Repository Interface Pattern

Repositories implement interfaces for testability and dependency injection:

```csharp
public interface INagiosRepository
{
    NagiosConfiguration NagiosConfiguration { get; }
    OperationStatus DbConnectionStatus { get; }
    OperationStatus GetDatabaseStatus { get; }
    NagiosServiceStateViews GetAllServiceData { get; }
    NagiosServicePerformanceViews GetAllPerformanceData { get; }
}
```

## Nagios Connector Details

### Database Entities

Maps directly to Nagios MySQL database tables:

| Entity | Table | Purpose |
|--------|-------|---------|
| `NagiosHosts` | `nagios_hosts` | Host definitions |
| `NagiosServices` | `nagios_services` | Service definitions |
| `NagiosServiceStatus` | `nagios_servicestatus` | Current service states |
| `NagiosHostGroups` | `nagios_hostgroups` | Host group definitions |
| `NagiosHostgroupMembers` | `nagios_hostgroup_members` | Host-to-group mappings |

### View Models

**NagiosServiceStateView** - Flattened view combining host, service, and status data:
```csharp
public class NagiosServiceStateView
{
    public string Id { get; set; }
    public string HostGroup { get; set; }
    public string HostAlias { get; set; }
    public string HostDisplayName { get; set; }
    public string HostAddress { get; set; }
    public string ServiceDisplayName { get; set; }
    public int ServiceCurrentState { get; set; }
    public string ServicePerfData { get; set; }
    public string ServiceOutput { get; set; }
    public DateTime StatusUpdateTime { get; set; }
}
```

**NagiosServicePerformanceView** - Extends state view with performance data parsing:
```csharp
public class NagiosServicePerformanceView : NagiosServiceStateView
{
    public virtual List<NagiosPerfValue> NagiosPerfValues { get; }
}
```

### Performance Data Parsing

The `NagiosServicePerformanceView.NagiosPerfValues` property parses Nagios performance data format:

```
Input:  "time=0.01 'dlr'=0;50;100;0;100 'ota'=1;50;100;0;100"
Output: List<NagiosPerfValue> with parsed metrics
```

The parsing uses regex pattern `^(([\.|\d]+\.?\d*)([Ee][+-]?(\d+))?)\s?(.*?)$` to extract numeric values and units.

### Filtering

`NagiosServiceStateFilter` supports multi-value filtering with space-separated values:

```csharp
var filter = new NagiosServiceStateFilter
{
    HostGroup = "XWS",
    HostAlias = "VMA021 VMA022 VMA023",
    ServiceDisplayName = "CPU Memory Disk"
};
```

Filter matching uses `SplitBy` (default: space) to match any of the provided values.

## NetIQ Connector Details

### Configuration

```csharp
public class NetiqConfiguration
{
    public DbSetting NetiqDb { get; set; }
    public TimeSpan CacheDatabaseTime { get; set; }
    public double OutdateHours { get; set; }  // For staleness detection
}
```

### Database Entities

NetIQ uses a more complex schema with multiple related tables:

| Entity | Table | Purpose |
|--------|-------|---------|
| `NetiqDbJob` | `Job` | Monitoring job definitions |
| `NetiqDbDataHeader` | `DataHeader` | Performance data headers |
| `NetiqDbObject` | `Object` | Monitored objects |
| `NetiqDbViews` | `Views` | View definitions |
| `NetiqDbViewHierarchy` | `ViewHierarchy` | View organization |
| `NetiqDbVirtualKS` | `VirtualKS` | Virtual knowledge scripts |

### View Models

**NetiqPerformanceDataView** and **NetiqHealthStateDataView** extend `NetiqDataView`:

```csharp
public class NetiqDataView
{
    public int? DataID { get; set; }
    public int? JobID { get; set; }
    public int? JobStatus { get; set; }
    public string RawKSName { get; set; }
    public string MachineName { get; set; }
    public string ServerName { get; set; }
    public double? LastVal { get; set; }
    public double? StatAvgVal { get; set; }
    public double? StatMaxVal { get; set; }
    public double? StatMinVal { get; set; }
}
```

### Health State Enumeration

```csharp
public enum NetiqState
{
    OffLine = 10,
    OnLine = 50,
    Unknown = 100
}
```

## Extension Methods

Extension methods in `{Connector}Extensions.cs` provide fluent querying capabilities:

```csharp
// Filtering
var filtered = services.Filter(filter);

// Performance data conversion
var perfViews = services.ToPerformanceRawViews();
var perfViews = services.ToPerformanceView();

// Health state transformations (NetIQ)
var pingViews = views.ToPingNetiqHealthStateDataViews();
var urlViews = views.ToAvailableForUrlNetiqHealthStateDataViews();
```

## Entity Framework Configuration

Repositories use Entity Framework 6 with connector-specific configurations:

**NagiosDbContext** - MySQL connection:
```csharp
// Uses MySql.Data.Entity.EF6
// Connection string built from MysqlDbSetting
```

**TwmDbContext** - SQLite connection:
```csharp
// Uses System.Data.SQLite
// Override OnModelCreating for SQLite-specific mappings
```

## Error Handling

All repositories return `OperationStatus` for operation results:

```csharp
public class OperationStatus
{
    public bool Status { get; set; }
    public string Message { get; set; }
    public Exception Exception { get; set; }
    
    public static OperationStatus CreateFromException(Exception ex);
}
```

Usage pattern:
```csharp
var dbStatus = nagiosRepo.GetDatabaseStatus;
if (!dbStatus.Status)
{
    Logger.Error($"Database check failed: {dbStatus.Message}");
}
```

## Testing

Unit tests are in `{Connector}.RepositoryTests` projects. Common test patterns:

```csharp
[TestMethod]
public void CanConnectDataBaseTest()
{
    INagiosRepository repo = new NagiosRepository(GetNagiosConfig);
    OperationStatus status = repo.DbConnectionStatus;
    Assert.AreNotEqual(false, status.Status, status.ToJson());
}

[TestMethod]
public void FilterTest()
{
    var filter = new NagiosServiceStateFilter { HostAlias = "VMA" };
    var filtered = services.Filter(filter);
    Assert.AreNotEqual(services.Count, filtered.Count);
}
```

## Dependencies

| Package | Version | Purpose |
|---------|---------|---------|
| EntityFramework | 6.1.3 | ORM |
| MySql.Data | 6.9.9 | MySQL connectivity |
| MySql.Data.Entity | 6.9.9 | MySQL EF provider |
| System.Data.SQLite.Core | 1.0.105.2 | SQLite connectivity |
| Newtonsoft.Json | 10.0.3 | JSON serialization |
| log4net | 2.0.8 | Logging |
| TimePeriodLibrary.NET | 2.1.1 | Time range operations |

## Build Output

All compiled assemblies are deployed to `Release.Packages\FsLibs.Nagios\` (or equivalent) with post-build events that:
1. Copy output files
2. Remove debug files (`.pdb`, `.xml`)
3. Clean up localized resource folders