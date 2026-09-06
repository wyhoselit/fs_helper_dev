# Other — FsWebApp-Modules

# FsWebApp Modules — FPG, TstarTel, TWM

Three independent Nancy modules exposing `/sdata/*` endpoints for performance and health-state dashboards. Each module wires into `IFsDashboardRepository` / `IWebAppRepository` and (for TWM) `ITwmRepository`.

---

## 1. FsWeb.WebApp.Modules.Fpg

**Purpose** — Transform raw SCOM performance counters into dashboard-ready `TopNAnalysisView` for FPG (Foreshow Performance Gateway) screens.

### Key components

| File | Role |
|------|------|
| `Extensions/FpgExtensions.cs` | Three extension methods: `ToFpgPerformanceFormat`, `ToWinRtFormat`, `ToWinRtDataTableFormat` |
| `sdata/FpgModule.cs` | Nancy module: `GET /sdata/fpg/scomperf`, `GET /sdata/fpg/winrt` |
| `Models/FpgWinRtView.cs` | DTO for WINRT step-by-step availability |

### Endpoints

| Route | Description | Output |
|-------|-------------|--------|
| `GET /sdata/fpg/scomperf` | CPU `% Processor Time`, Memory `PercentMemoryUsed`, Disk `% Free Space`, Disk `% Idle Time` grouped by host | `TopNAnalysisView` (JSON/CSV/HTML) |
| `GET /sdata/fpg/winrt` | WINRT availability monitors parsed from `MonitorName` regex | `TopNAnalysisView` with step columns |

### Data flow

```mermaid
flowchart LR
    A[FsDbPerformanceView] --> B[FpgExtensions.ToFpgPerformanceFormat]
    A --> C[FpgExtensions.ToWinRtDataTableFormat]
    B --> D[TopNAnalysisView]
    C --> D
    D --> E[/sdata/fpg/scomperf]
    D --> F[/sdata/fpg/winrt]
```

### `ToFpgPerformanceFormat` logic
1. Group `FsPerformanceView` by `HostAlias`
2. Per host pick latest values for:
   - CPU → `% Processor Time`
   - Memory → `PercentMemoryUsed`
   - Disk usage → `% Free Space` → `100 - value`
   - Disk time → `% Idle Time` → `100 - value` (floor 0)
3. Apply `config.Replace` dictionary (case-insensitive) to `HostAlias`
4. Sort by `config.Sort` (`cpu`, `-cpu`, `mem`, `-mem`, `diskusage`, `-diskusage`, `disktime`, `-disktime`)
5. Flatten each disk into a row (ExpandoObject) with columns `A-HostAlias` … `G-DiskTime`

### `ToWinRtDataTableFormat` logic
1. Filter `MonitorName` matching `WINRT.*Availability`
2. Parse with regex:
   ```
   .*\((.*)\)_(.*) <Availability \((.*?)\).*(Step.*?):(.*)>
   |.*\((.*)\)_(.*) <Availability.*(Step.*?):(.*)>
   ```
   Extracts `group`, `step`, `description`
3. Map `Value == 0` → `AlertState.OffLine` else `OnLine`
4. Pivot into `DataTable` with dynamic columns per step (`Step 1`, `Step 1AlertState`, …)
5. Return `TopNAnalysisView` with `AlertSummary` counts

### Caching
`InMemoryCache` keyed by `Type.FullName + filters.ToJsonNullIgnore()`, TTL 10 s.

---

## 2. FsWeb.WebApp.Modules.TstarTel

**Purpose** — Expose TstarTel-specific performance (CPU, Memory, Disk) and health-state (POSFOS, Estore) endpoints.

### Key components

| File | Role |
|------|------|
| `sdata/TstarTelSdataModules.cs` | Nancy module with 5 `GET` endpoints |
| `TStarTelModule.cs` | UI entry point (`/tstartel`) registering side menu |

### Endpoints

| Route | Filter | Notes |
|-------|--------|-------|
| `GET /sdata/tstartel/cpu` | `DisplayName = "CPU.Usage.5_min_avg_Load@v1"` (Windows) + `CPU.Stats.idle@v0` (Unix, formula `100-v`) | Merged via `FsDbPerformanceList` |
| `GET /sdata/tstartel/mem` | `ObjectName = "Memory_usage@v[14] Physical_memory@v[14]"` | Min/Max/Avg recalculated from `@v1`/`@v4` |
| `GET /sdata/tstartel/disk` | `DisplayName = "Disk.Usage.*@v[14]"` | GB→MB conversion (×125) for Min/Max |
| `GET /sdata/tstartel/posfos` | `MonitorName = "url"` | Health-state group-by-host |
| `GET /sdata/tstartel/estore` | `MonitorName = "url j sql"`, `Group = "estore"` | Health-state group-by-host |

### Common pipeline
1. Bind `FsDbPerformanceFilter` / `FsDbHealthStateFilter`
2. Bind `ApiRequestConfig` (sort, paging, color schema)
3. Fetch via `IFsDashboardRepository` (cached 20 s via `InMemoryCache`)
4. `ApplyAlertState` → `ApplyFormatAnalysisView` → shape fields → paginate
5. Return `Negotiate` with `X-Pagination` header

### Caching
Static `InMemoryCache` per method, key = method name + filter JSON, TTL 20 s.

---

## 3. FsWeb.WebApp.Modules.Twm

**Purpose** — DCMS (Data Center Management System) configuration UI + health-state endpoints enriched with DCMS contact/owner data.

### Key components

| File | Role |
|------|------|
| `TwmModule.cs` | UI (`/twm`), repo config CRUD, DCMS settings CRUD |
| `sdata/TwmDcmsModule.cs` | Health-state endpoints: `/host`, `/port`, `/process`, `/database`, `/service`, `/urlcheck` |
| `Helper/TwmDcmsExtensions.cs` | `ApplyDcms`, `GetOwner`, `GetHealthStateKey` |
| `Core/TwmRepoRegistrations.cs` | Registers `ITwmRepository → TwmRepository` (Singleton) |

### Endpoints

#### Configuration UI (`/twm`)
| Route | Method | Description |
|-------|--------|-------------|
| `/` | GET | Angular view |
| `/CleanCache` | GET | `ITwmRepository.CleanCache()` |
| `/CacheStatus` | GET | `ITwmRepository.CacheStatus()` |
| `/GetAllContact` | GET | List `TwmContact` |
| `/repoConfig` | GET/POST | Read/save DB connection config |
| `/dcmssettings` | GET | List `TwmDcmsSetting` |
| `/dcmssave` | POST/DELETE | Upsert/delete `TwmDcmsSetting` |

#### Health-state data (`/sdata/twm/*`)
| Route | Filter | Replace rules |
|-------|--------|---------------|
| `/host` | `MonitorName = "Computer.Not.Reachable pingmachine"` | — |
| `/port` | `FullName = "tcpportcheck.*: porthealth"`, `MonitorName = "Availability porthealth"` | `:\d*$` → `Port $1` |
| `/process` | `FullName = "ProcessMonitoring processdown"`, `MonitorName = "Availability processdown"` | `.*Process:.` → `` |
| `/urlcheck` | `FullName = "urlcheck"` | `.*;urlcheck:.` → `` |
| `/database` | `FullName = "sql.*: database"` | — |
| `/service` | `FullName = "service.*: service"` | — |

All endpoints:
1. Bind `FsDbHealthStateFilter` + `ApiRequestConfig`
2. Default sort: `healthState,-inMaintenance,-modificationTime`
3. Fetch `TopNHealthStateAnalysisView` via `IFsDashboardRepository`
4. Merge `Critical` into `OffLine`, `Warning` into `OnLine`
5. `ApplyDcms(_twmRepo)` → enriches `ExternalKey`, `Owner`
6. `ApplyReplace` → regex replacements on display fields
7. Sort, paginate, shape fields → `TopNArray`

### `TwmDcmsExtensions.ApplyDcms`
```csharp
stateViews.Select(s => {
    s.ExternalKey = s.GetHealthStateKey();
    s.Owner = s.GetOwner(twmRepo);
    return s;
})
```

#### `GetHealthStateKey` patterns
| Monitor pattern | Key format |
|-----------------|------------|
| `GPU_URLcheck_` | `.*:<extracted>` |
| `Microsoft.SQLServer` | `{HostAlias}:{DisplayName}` |
| `DisplayName` contains `;Process:` | `{HostAlias}:{instance}` |
| `DisplayName` matches `Port_*_*` | `{server}:{instance}` |
| `DisplayName` matches `Port_*` | `{server}` |
| `HostAlias` contains `:` (no `://`) | host part before `:` |
| fallback | `HostAlias` |

#### `GetOwner`
1. Try `twmRepo.GetContactView("^" + key + "$")`
2. Fallback `twmRepo.GetContactView("^" + HostAlias + "$")`
3. Return `AdminsPhone` if `AlertState ∈ {OffLine, Critical}` else `Admins`

### Caching
`InMemoryCache` per endpoint, TTL 30 s (field `_cacheTime` unused; hard-coded in `GetOrSet`).

---

## Cross-module dependencies

```mermaid
graph TD
    subgraph Fpg
        FpgMod[FpgModule] --> FpgExt[FpgExtensions]
        FpgMod --> FsDbRepo[IFsDashboardRepository]
        FpgMod --> WebAppRepo[IWebAppRepository]
        FpgMod --> Cache[InMemoryCache]
    end

    subgraph TstarTel
        TstarMod[TstarTelSdataModules] --> FsDbRepo
        TstarMod --> WebAppRepo
        TstarMod --> Cache2[InMemoryCache]
    end

    subgraph Twm
        TwmMod[TwmModule] --> TwmRepo[ITwmRepository]
        TwmMod --> WebAppRepo
        TwmDcmsMod[TwmDcmsModule] --> FsDbRepo
        TwmDcmsMod --> WebAppRepo
        TwmDcmsMod --> TwmRepo
        TwmDcmsMod --> TwmExt[TwmDcmsExtensions]
        TwmDcmsMod --> Cache3[InMemoryCache]
    end

    FsDbRepo --> RepoImpl[FsDashboardRepository]
    WebAppRepo --> WebAppImpl[WebAppRepository]
    TwmRepo --> TwmImpl[TwmRepository]
```

---

## Shared patterns

| Pattern | Used in |
|---------|---------|
| `this.Bind<T>()` / `this.BindTo<Dictionary<string,string>>()` | All modules |
| `ApiRequestConfig` (sort, page, fields, replace, color schema) | All modules |
| `StatusDataItem` wrapper + `Negotiate` with `X-Pagination` header | All modules |
| `InMemoryCache.GetOrSet(key, factory, TTL)` | All modules |
| `ApplyColorSchema(webAppRepo)` → `ApplyColorRange(analysisValue)` → `ApplyFormatAnalysisView` | Fpg, TstarTel, Twm |
| `DataShapedObject(fields?)` for dynamic field selection | All modules |

---

## Build & deployment

Each module is a separate `.csproj` targeting **net461** with identical post-build `xcopy`/`7z` packaging to `Release.Packages\FsWebApp.<Module>\` and `FSWebApp.Releases\FsWebApp.<Module>\InstallPackage\`.

Key references:
- `Foreshow.Helper`, `Foreshow.Helper.Model` (local `Release.Packages\FsLibs\`)
- `log4net 2.0.8`, `Nancy 1.4.4`
- Project refs: `FsDashboard.Model`, `FsWeb.Models`, `FsWeb.Repository`, `FsWeb.WebApp.Helpers`
- TWM adds `FsHelper.Twm.Repository` + `MySql.Data.Entity.EF6`

---

## Extending a new endpoint

1. Add `GET["/newpath"]` in appropriate `NancyModule`
2. Bind filter + `ApiRequestConfig`
3. Fetch via repository (use `InMemoryCache` for hot paths)
4. Apply standard pipeline: `ApplyAlertState` → `ApplyFormatAnalysisView` → `ApplyReplace` → `ApplySort` → paginate → `DataShapedObject`
5. Return `Negotiate` with `X-Pagination` header
6. Register side menu in ctor via `webAppRepo.SideMenus.AddMenu` if UI needed

---

## Known quirks / tech debt

- **Regex parsing in `ToWinRtFormat`** — two alternating patterns; fragile if monitor naming changes.
- **ExpandoObject row flattening** — `ToFpgPerformanceFormat` creates one row per disk; CPU/Memory repeated per row.
- **Hard-coded cache TTLs** (10 s, 20 s, 30 s) — no config.
- **Empty catch blocks** in `TstarTelSdataModules` — swallow bind exceptions, default to empty filter/config.
- **`TwmDcmsModule` truncated** — `/database`, `/service` endpoints cut off in source; assume same pattern as `/process`.
- **`TwmRepoRegistrations` singleton** — `TwmRepository` holds DB connection; ensure thread-safety.