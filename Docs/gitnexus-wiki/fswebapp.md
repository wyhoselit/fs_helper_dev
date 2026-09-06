# FsWebApp

# FsWebApp

Monitoring aggregation and visualization ecosystem. Collects telemetry from backend monitoring platforms (Nagios, SCOM, SiteScope, NetIQ), normalizes metrics into unified schemas, serves via NancyFX host and tenant-specific plugins.

## Architecture

```mermaid
graph TD
    Host["[WebApp](fswebapp-webapp.md)<br/>NancyFX Host"] --> Plugins["[Modules](fswebapp-modules.md)<br/>Plugins: Fpg, TstarTel, Twm"]
    Host --> Helpers["[Helpers](fswebapp-fsweb-webapp-helpers.md)<br/>Model Binders & Alert Logic"]
    Host --> DashEngine["[Dashboard](fswebapp-dashboard.md)<br/>WebAppStatusHelper & Status Provider"]
    
    Plugins --> Repo["[Repository](fswebapp-repository.md)<br/>FsDashboardRepository & Caching"]
    DashEngine --> Repo
    
    Repo --> DataLayer["[DataLayer](fswebapp-datalayer.md)<br/>Models, Enums, Filters"]
    Repo --> Connectors["[Connector](fswebapp-connector.md)<br/>Nagios, SCOM, SiteScope, NetIQ"]
    Connectors --> DataLayer
```

## Sub-Modules

* **[FsWebApp — WebApp](fswebapp-webapp.md)**: Entry application. Self-hosted NancyFX service managed via Topshelf. Hosts ELK configuration interfaces and CSV export handlers.
* **[FsWebApp — Modules](fswebapp-modules.md)**: Dynamic tenant plugins loaded from `/Plugins/` (`FsWeb.WebApp.Modules.Fpg`, `TstarTel`, `Twm`). Implements custom shaping, DCMS integration, metric resolution.
* **[FsWebApp — FsWeb.WebApp.Helpers](fswebapp-fsweb-webapp-helpers.md)**: NancyFX HTTP utilities. Provides `DynamicModelBinder`, `StringDictionaryBinder`, and alert transformation rules (`AnalyzeAlertState`).
* **[FsWebApp — Dashboard](fswebapp-dashboard.md)**: UI status builder (`WebAppStatusHelper`, `WebAppHelper`). Constructs `FolderItemDescription` performance and health trees, manages URL endpoints with cache controls.
* **[FsWebApp — Repository](fswebapp-repository.md)**: Telemetry orchestration engine (`FsDashboardRepository`, `FsDashboardEngine`). Handles L1 in-memory cache, L2 SQLite cache, queries backend engines.
* **[FsWebApp — Connector](fswebapp-connector.md)**: Hardware/service adapters (`FSHelper.Nagios`, SCOM SDK, SiteScope Web References). Queries MySQL/SQL Server stores, parses perfdata into `NagiosPerfValue` objects.
* **[FsWebApp — DataLayer](fswebapp-datalayer.md)**: Shared domain contracts (`AlertState`, `StatusDataItem`, `TopNAnalysisView`, `FsDbPerformanceFilter`).

## Core End-to-End Workflows

### 1. Telemetry Query & Normalization
1. External client queries tenant endpoint in `Modules` (e.g., `ApiPerformanceModule`, `TwmDcmsModule`).
2. Module binds parameters using `Helpers.DynamicModelBinder` into `FsDbPerformanceFilter`.
3. Module calls `IFsDashboardRepository.GetPerformanceViews` or `GetCacheStatus`.
4. `FsDashboardEngine` checks `InMemoryCache` and `SqlLiteCacheRepository`.
5. On cache miss, engine delegates to specific `Connector` (e.g., `NagiosRepository` or `ScomDbContext`).
6. Raw data transforms into unified `DataLayer` types (`TopNAnalysisView`, `StatusDataItem`) and returns up stack.

### 2. Status Tree Generation
1. Dashboard client invokes `WebAppStatusHelper` in `Dashboard`.
2. `WebAppHelper.GetData` requests data formatted by `StatusUrlFormat`.
3. Engine maps returned status items to alert categories (`AlertState`, `AlertStateColor`).
4. `WebAppStatusHelper` outputs structured `FolderItemDescription` graph to render UI navigation tree.