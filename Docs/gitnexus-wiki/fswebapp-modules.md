# FsWebApp — Modules

# FsWebApp — Modules

Plugin subsystem for Foreshow WebApp. Hosts customer-specific NancyFX modules (`Fpg`, `TstarTel`, `Twm`) compiled as separate assemblies and loaded from `/Plugins/` directory. Provides custom metric shaping, health-state aggregations, DCMS integration, and API formatting.

```mermaid
graph TD
    Host[FsWebApp Host Application] -->|Scans Plugins| Fpg[FsWeb.WebApp.Modules.Fpg]
    Host -->|Scans Plugins| Tstar[FsWeb.WebApp.Modules.TstarTel]
    Host -->|Scans Plugins| Twm[FsWeb.WebApp.Modules.Twm]

    Fpg -->|Queries| Repo[IFsDashboardRepository]
    Tstar -->|Queries| Repo
    Twm -->|Queries| Repo
    Twm -->|Resolves Contact / DCMS| TwmRepo[ITwmRepository]

    Fpg -->|Shapes View| FpgExt[FpgExtensions]
    Twm -->|Resolves Keys / Owners| TwmExt[TwmDcmsExtensions]
```

---

## 1. Plugin Packaging & Discovery

Projects target `.NET Framework 4.6.1`. Built DLLs match `*Modules*.dll` and move into `Plugins/` via MSBuild post-build target. Nancy discovers `NancyModule` and `IRegistrations` implementations automatically on startup.

---

## 2. FPG Module (`FsWeb.WebApp.Modules.Fpg`)

Processes System Center Operations Manager (SCOM) and WinRT synthetic availability metrics.

### Endpoints (`SdataFpgModule`)

Base path: `/sdata/fpg`

*   `GET /sdata/fpg/scomperf`
    *   Binds: `FsDbPerformanceFilter`, `ApiRequestConfig`.
    *   Target Objects: `% Processor Time`, `PercentMemoryUsed`, `% Free Space`, `% Idle Time`.
    *   Caching: `InMemoryCache` key built from full type name and serialized filter; 10s TTL.
    *   Output: Transformed via `FpgExtensions.ToFpgPerformanceFormat`. Aggregates CPU, memory, and per-disk breakdown into `TopNAnalysisView`.
*   `GET /sdata/fpg/winrt`
    *   Binds: `FsDbPerformanceFilter`, `ApiRequestConfig`.
    *   Filter: `MonitorName = "WINRT.*Availability"`.
    *   Caching: 10s TTL.
    *   Output: Transformed via `FpgExtensions.ToWinRtDataTableFormat`. Converts multi-step regex availability logs to step-wise columns.

### Transformation Logic (`FpgExtensions`)

*   **`ToFpgPerformanceFormat(IEnumerable<FsPerformanceView>, ApiRequestConfig)`**
    *   Groups by `HostAlias`.
    *   Calculates disk free percentage inverse (`100 - FreeSpace`).
    *   Applies sorting keys: `cpu`, `-cpu`, `mem`, `-mem`, `diskusage`, `-diskusage`, `disktime`, `-disktime`.
    *   Flattens structured objects into dynamic key-value properties prefixed `A-HostAlias` through `G-DiskTime` for table rendering.
*   **`ToWinRtFormat` / `ToWinRtDataTableFormat`**
    *   Parses monitor names via regex pattern:
        `@".*\((.*)\)_(.*) <Availability \((.*?)\).*(Step.*?):(.*)>|.*\((.*)\)_(.*) <Availability.*(Step.*?):(.*)>"`
    *   Maps state value: `0` $\rightarrow$ `AlertState.OffLine`, `1` $\rightarrow$ `AlertState.OnLine`.
    *   Pivots discrete step events (`Step 1`, `Step 2`, `Step 3`) into a single record per test group.

---

## 3. TstarTel Module (`FsWeb.WebApp.Modules.TstarTel`)

Handles performance metrics and health checks for Taiwan Star Telecom systems.

### Endpoints (`TstarTelSdataModules` & `TStarTelModule`)

Base path: `/sdata/tstartel` (UI base: `/tstartel`)

*   `GET /sdata/tstartel/cpu`
    *   Aggregates Windows (`CPU.Usage.5_min_avg_Load@v1`) and Unix (`CPU.Stats.idle@v0`, formula `100-v`) metric streams.
    *   Cache: 20s TTL via `InMemoryCache`.
*   `GET /sdata/tstartel/mem`
    *   Filter: `ObjectName = "Memory_usage@v[14] Physical_memory@v[14]"`.
    *   Computes usage percentage:
        $$\text{Avg} = \frac{\sum \text{Value}_{@v1}}{\sum \text{Value}_{@v4}} \times 100$$
*   `GET /sdata/tstartel/disk`
    *   Filter: `DisplayName = "Disk.Usage.*@v[14]"`.
    *   Converts gigabyte values to megabytes (`Value * 125`) before summing.
*   `GET /sdata/tstartel/posfos`
    *   Filter: `MonitorName = "url"`.
    *   Uses `GetTopNHealthStateHostAliasGroupAnalysisView`.
*   `GET /sdata/tstartel/estore`
    *   Filter: `MonitorName = "url j sql"`, `Group = "estore"`.

---

## 4. TWM Module (`FsWeb.WebApp.Modules.Twm`)

Integrates Taiwan Mobile DCMS (Data Center Management System) owner/contact mappings with SCOM health checks.

### IoC Registration (`TwmRepoRegistrations`)

Implements Nancy `IRegistrations`. Binds `ITwmRepository` to `TwmRepository` with default transient lifetime.

### Endpoints (`TwmModule` & `TwmDcmsModule`)

*   **Configuration API (`/twm`)**:
    *   `GET /twm/repoConfig` / `POST /twm/repoConfig`: Read and update repository key-value configuration.
    *   `GET /twm/GetAllContact`: Retrieve all synced contacts (`TwmContact`).
    *   `GET /twm/dcmssettings`, `POST /twm/dcmssave`, `DELETE /twm/dcmssave/{id:int}`: CRUD operations for DCMS sync targets.
    *   `GET /twm/CleanCache`, `GET /twm/CacheStatus`: Cache management endpoints.
*   **Health State API (`/sdata/twm`)**:
    *   `GET /sdata/twm/host`: `MonitorName = "Computer.Not.Reachable pingmachine"`.
    *   `GET /sdata/twm/port`: `FullName = "tcpportcheck.*: porthealth"`, `MonitorName = "Availability porthealth"`.
    *   `GET /sdata/twm/process`: `FullName = "ProcessMonitoring processdown"`, `MonitorName = "Availability processdown"`.
    *   `GET /sdata/twm/urlcheck`: `FullName = "urlcheck"`.

### DCMS Enrichment Pipeline (`TwmDcmsExtensions`)

`ApplyDcms` processes each `FsHealthStateView`:
1.  **Extract Key (`GetHealthStateKey`)**:
    *   URL checks: `GPU_URLcheck_(.*) <.*>` $\rightarrow$ `.*:$1`
    *   SQL server: `$HostAlias:$DisplayName`
    *   Process checks: `.*;Process: (.*)` $\rightarrow$ `$HostAlias:$1`
    *   Port checks: `Port_(.*)_(.*)` $\rightarrow$ `$1:$2` or `Port_(.*)` $\rightarrow$ `$1`
    *   Colon endpoints: `PH88N151:9998` $\rightarrow$ `PH88N151`
2.  **Resolve Owner (`GetOwner`)**:
    *   Queries `ITwmRepository.GetContactView` using regex key match.
    *   Falls back to `HostAlias` match.
    *   Selects `AdminsPhone` if `AlertState` is `OffLine` or `Critical`; otherwise selects `Admins`.

---

## 5. Common Patterns Across Modules

*   **Menu Registration**: Modules run idempotent side-menu registration on first load via static flag (`_menuAdded`) using `IWebAppRepository.SideMenus.AddMenu`.
*   **Dynamic Response Negotiation**: Nancy handlers use `Negotiate.WithView(...).WithModel(...).OrPartial(...)` to support HTML, JSON, and CSV rendering from single endpoints.
*   **Pagination**: All `/sdata/*` endpoints bind `ApiRequestConfig` and write response header `X-Pagination` via extension `GetPaginationHeader`.