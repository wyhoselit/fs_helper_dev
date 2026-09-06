# Other — FsWebApp

# FsWebApp – module overview

## purpose
host ASP.NET MVC web application for Foreshow platform  
expose status dashboard, ELK integration, test harnesses  

## solution layout
```
FsWebApp.ELK.sln
├─ App                (solution folder)
├─ Dashboard          (status provider, engine)
├─ .nuget             (packages.config)
├─ DataLayer          (models, repository, ELK repo)
├─ WebApp
│   ├─ FsWeb.WebApp               (main web app project)
│   ├─ FsWeb.WebApp.Elk           (ELK specific web app)
│   └─ Tests
│       ├─ FsWeb.WebApp.Tests      (unit tests)
│       └─ FsWeb.WebApp.ElkTests   (ELK tests)
├─ Modules
│   ├─ FsWeb.WebApp.Modules
│   │   ├─ Twm
│   │   ├─ Fpg
│   │   ├─ TstarTel
│   │   └─ Tests
│   └─ FsWeb.WebApp.Helpers
├─ Connector
│   ├─ FSHelper.Nagios
│   ├─ FSHelper.SCOM
│   ├─ FSHelper.NetIQ
│   └─ FSHelper.Twm
├─ Scom
├─ Nagios
├─ Netiq
├─ Twm
├─ FPG
├─ TstarTel
└─ References
```

## key projects
| project | path | role |
|---------|------|------|
| `FsWeb.WebApp` | `WebApp\FsWeb.WebApp\FsWeb.WebApp.csproj` | core MVC site, routes, controllers, views |
| `FsWeb.WebApp.Elk` | `WebApp\FsWeb.WebApp.Elk\FsWeb.WebApp.Elk.csproj` | ELK‑specific UI, index dashboards |
| `FsWeb.WebApp.Tests` | `WebApp\Tests\FsWeb.WebApp.Tests\FsWeb.WebApp.Tests.csproj` | unit tests for core site |
| `FsWeb.WebApp.ElkTests` | `WebApp\Tests\FsWeb.WebApp.ElkTests\FsWeb.WebApp.ElkTests.csproj` | ELK UI tests |
| `FsWeb.WebApp.Modules` | `Modules\FsWeb.WebApp.Modules\FsWeb.WebApp.Modules.csproj` | shared module infrastructure |
| `FsWeb.WebApp.Modules.Twm` | `Modules\FsWeb.WebApp.Modules.Twm\FsWeb.WebApp.Modules.Twm.csproj` | TW‑M integration |
| `FsWeb.WebApp.Modules.Fpg` | `Modules\FsWeb.WebApp.Modules.Fpg\FsWeb.WebApp.Modules.Fpg.csproj` | FPG integration |
| `FsWeb.WebApp.Modules.TstarTel` | `Modules\FsWeb.WebApp.Modules.TstarTel\FsWeb.WebApp.Modules.TstarTel.csproj` | TstarTel integration |
| `FsWeb.WebApp.Helpers` | `FsWeb.WebApp.Helpers\FsWeb.WebApp.Helpers.csproj` | utility helpers, extension methods |
| `FsWeb.Elk.Repository` | `DataLayer\FsWeb.Elk.Repository\FsWeb.Elk.Repository.csproj` | data access for ELK |
| `FsWeb.Repository` | `DataLayer\FsWeb.Repository\FsWeb.Repository.csproj` | generic data access |
| `FsWeb.Models` | `DataLayer\FsWeb.Models\FsWeb.Models.csproj` | domain entities |
| `FsWeb.Status.Provider` | `Dashboard\FsWeb.Status.Provider\FsWeb.Status.Provider.csproj` | status data source |
| `FsWeb.Status.Engine` | `Dashboard\FsWeb.Status.Engine\FsWeb.Status.Engine.csproj` | status computation engine |
| `FsDashboard.Model` | `DataLayer\FsDashboard.Model\FsDashboard.Model.csproj` | dashboard view models |
| `FsDashboard.ModelTests` | `DataLayer\FsDashboard.ModelTests\FsDashboard.ModelTests.csproj` | model unit tests |
| `FSHelper.*` | `Connector\*` | external system connectors (Nagios, SCOM, NetIQ, SiteScope, TW‑M) |
| `Samples` | `Samples` | demo data sources (simulation, stock quote) |

## project dependencies
* core web app (`FsWeb.WebApp`) depends on:
  * `FsWeb.Repository`
  * `FsWeb.Models`
  * `FsWeb.Status.Provider`
  * `FsWeb.Status.Engine`
  * `FsWeb.WebApp.Helpers`
* ELK web app (`FsWeb.WebApp.Elk`) depends on:
  * `FsWeb.Elk.Repository`
  * same core dependencies as above
* module projects (`Twm`, `Fpg`, `TstarTel`) depend on core web app and respective connectors
* connector projects expose repository interfaces used by modules and core site
* test projects reference corresponding implementation projects

## build configurations
* Debug / Release for Any CPU, Mixed Platforms, x86
* MonoDebug / MonoRelease configurations for cross‑platform builds
* solution maps each project GUID to its folder; nested projects track logical grouping (e.g., modules under `Modules`)

## npm / bower
* `package.json` declares dev dependency on `bower@~1.7.2`  
  used for front‑end asset management (not required for core compilation)

## CSS palette
* `WE-Palette.css` defines global color variables (`@global { color: #… }`)  
  consumed by UI components via custom `-we-palette` syntax

## integration points
* status provider (`FsWeb.Status.Provider`) supplies JSON API consumed by MVC controllers
* ELK repository (`FsWeb.Elk.Repository`) queried by ELK UI controllers to render Kibana dashboards
* connector repositories inject external system data (Nagios alerts, SCOM events, NetIQ metrics) via DI containers in web app startup
* modules register routes under `/modules/*` and extend site navigation through shared helpers

## mermaid diagram – high‑level architecture
```mermaid
graph TD
    WebApp[FsWeb.WebApp] --> Repo[FsWeb.Repository]
    WebApp --> Models[FsWeb.Models]
    WebApp --> StatusProv[FsWeb.Status.Provider]
    WebApp --> StatusEng[FsWeb.Status.Engine]
    WebApp --> Helpers[FsWeb.WebApp.Helpers]

    ElkWeb[FsWeb.WebApp.Elk] --> ElkRepo[FsWeb.Elk.Repository]
    ElkWeb --> Repo
    ElkWeb --> Models
    ElkWeb --> StatusProv
    ElkWeb --> StatusEng

    Modules-->Twm[FsWeb.WebApp.Modules.Twm]
    Modules-->Fpg[FsWeb.WebApp.Modules.Fpg]
    Modules-->Tstar[FsWeb.WebApp.Modules.TstarTel]

    Twm --> Nagios[FSHelper.Nagios.Repository]
    Fpg --> SCOM[FSHelper.SCOM.Repository]
    Tstar --> NetIQ[FsHelper.Netiq.Repository]

    Tests-->WebTests[FsWeb.WebApp.Tests]
    Tests-->ElkTests[FsWeb.WebApp.ElkTests]

    style WebApp fill:#f9f9f9,stroke:#2c77ba
    style ElkWeb fill:#f9f9f9,stroke:#58b3f0
```

## adding new feature
1. create new MVC controller in `FsWeb.WebApp` or `FsWeb.WebApp.Elk` as needed  
2. add view under corresponding `Views` folder, reference palette colors via `-we-palette`  
3. register route in `RouteConfig.cs` (core or ELK)  
4. if external data required, add repository interface in appropriate connector project, implement, register in DI container within `Startup.cs`  
5. write unit test in matching test project, reference implementation project  

## troubleshooting
* missing connector assembly → ensure `Connector` project built before web app (project dependencies enforce order)  
* CSS colors not applied → verify `WE-Palette.css` is included in layout `<head>` and referenced by view stylesheets  
* bower packages not found → run `npm install && bower install` in solution root before front‑end build tasks  