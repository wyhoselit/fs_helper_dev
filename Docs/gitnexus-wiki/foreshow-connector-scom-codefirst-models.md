# Foreshow.Connector — Scom.CodeFirst.Models

# Scom.CodeFirst.Models

Object-relational mapping (ORM) layer for Microsoft System Center Operations Manager (SCOM) database. Maps SCOM operational database tables and views to C# entities using Entity Framework 6 Code-First.

```mermaid
graph TD
    DB[(SCOM DB / OperationsManagerTrend)] -->|EF6 SqlClient| SCF[Scom.CodeFirst.Models]
    SCF -->|PerformanceCounter| FSD[FSDashboard.Model]
    SCF -->|ManagementPack| SCOM_SDK[Foreshow.Helper.SCOM]
    SCF -->|Task| ASYNC[Async Sample Modules]
```

## Runtime & Dependencies

- **Target Framework:** .NET Framework 4.5.2
- **ORM:** EntityFramework 6.1.3 (`EntityFramework.SqlServer`)
- **Assembly Name:** `Scom.CodeFirst.dll`
- **Root Namespace:** `Scom.CodeFirst`
- **Default Connection Name:** `ScomOperationmanager` (Target: `OperationsManagerTrend` database)

## Key Components

Module contains entity definitions mapped to SQL tables and database views in Operations Manager:

### 1. Operational Views (`Views/`)
Map core SCOM data structures for alerts, health state, tasks, events, and performance counters:
- **Alerts & Overrides:** `AlertView`, `AllOverrideView`, `AllOverrideViewLocalized`, `InstanceOverrideView`, `MonitorOverride`
- **Monitoring Infrastructure:** `MonitorView`, `MonitorTypeView`, `RuleView`, `DiscoveryView`, `DiagnosticView`, `RecoveryView`
- **Operational Data:** `EventView`, `EventAllView`, `PerformanceCounterView`, `PerformanceDataAllView`, `PerformanceDataInsertView`
- **System Center Entities:** `EnterpriseManagementObjectView`, `ManagedEntityGenericView`, `RelationshipGenericView`, `MaintenanceModeView`

### 2. Managed Type Views (`Views/M/MTV/`)
Structured mappings for hardware, application, and vendor Management Pack (MP) discovered types:
- **Dell Hardware (`MTV_Dell/`):** Chassis (`CMC`, `DRACMC`), remote access (`iDRAC6`, `iDRAC7`, `DRAC5`), storage controllers, power supplies, sensors, and Windows server hardware watchers.
- **Microsoft Core & Workloads (`MTV_Microsoft/`):** Windows Server (2003, 2008, 6.2/2012), IIS (2000, 2003, 2008, 6.2), SQL Server (2008, 2008 R2), Active Directory, Linux/Unix agents (RHEL, Universal), and APM (Application Performance Monitoring) components.
- **Veeam VMware Extensions (`MTV_Veeam/`):** vCenter topologies, datastores, clusters, ESXi hosts, resource pools, virtual machines (`VMGUEST`), networks, and storage containers.
- **System & Network Management (`MTV_System/`):** Network devices, VLANs, SNMP nodes, physical rack packages, network interfaces, and host connections.
- **Third-Party Extensions:** `MTV_eXcSoftware` non-Windows proxy monitoring metrics (CPU, disk, network, memory).

### 3. Core Tables (`Tables/`)
Direct entity mappings for core database records:
- `ManagementPack`: SCOM management pack definitions and metadata.
- `PerformanceCounter`: Counter registration and metric metadata.
- `Task`: Console and agent background task definitions.

## Consumer Integrations

- **`Foreshow.Helper.SCOM.SDK.MpHelper`:** Imports management packs via `ManagementPack` entity.
- **`DataLayer.FSDashboard.Model.FsDbPerformanceInfo`:** Reads performance metrics via `PerformanceCounter` entity.
- **`Sample.AsyncSample.AsyncSampleLibs` / `CalculatorAsync`:** Consumes background execution definitions via `Task` entity.

## Configuration

Database connection settings defined in `App.config`:

```xml
<connectionStrings>
  <add name="ScomOperationmanager" 
       connectionString="data source=.;initial catalog=OperationsManagerTrend;integrated security=True;MultipleActiveResultSets=True;App=EntityFramework" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```