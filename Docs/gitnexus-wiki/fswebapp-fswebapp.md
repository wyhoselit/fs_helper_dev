# FsWebApp — FsWebApp

# FsWebApp

Root solution module for FsWebApp ecosystem. Aggregates web applications, data connectors, dashboard status engine, and tenant-specific client modules.

## Architecture

```mermaid
graph TD
    App[App / WebApp UI] --> Modules[App.Modules: Twm, Fpg, TstarTel]
    App --> Dashboard[Dashboard: Status.Engine & Providers]
    App --> DataLayer[DataLayer: Repository, Models, Elk.Repository]
    Dashboard --> Connector[Connectors: Nagios, SCOM, NetIQ, SiteScope, Twm]
    DataLayer --> Connector
```

## Solution Structure (`FsWebApp.ELK.sln`)

Solution groups components into Visual Studio solution folders:

### 1. App (`App`)
* `WebApp\FsWeb.WebApp\FsWeb.WebApp.csproj`: Primary web application entry point.
* `WebApp\FsWeb.WebApp.Elk\FsWeb.WebApp.Elk.csproj`: ELK-specific web interface.
* `FsWeb.WebApp.Helpers\FsWeb.WebApp.Helpers.csproj`: Shared web application helper utilities.
* `WebApp\Tests\FsWeb.WebAppTests`: Unit tests for main web app.
* `WebApp\Tests\FsWeb.WebApp.ElkTests`: Unit tests for ELK web app.

### 2. Dashboard (`Dashboard`)
Status evaluation and telemetry display infrastructure:
* `FsWeb.Status.Engine`: Core status calculation and rule engine.
* `FsWeb.Status.Provider`, `FsWeb.Status.Provider.4-2`, `FsWeb.Status.Provider-5.3`: Versioned status provider implementations.
* `Dashboard\Samples`: Simulation data providers (`SimulationDataProvider`, `SimulationDataProvider.Delay`, `StockQuoteProvider`).
* Unit test suites: `FsWeb.Status.EngineTests`, `FsWeb.Status.Provider.Tests`.

### 3. DataLayer (`DataLayer`)
* `FsWeb.Models`: Domain entities and core viewmodels.
* `FsWeb.Repository`: Standard persistence layer.
* `FsDashboard.Model`: Dashboard-specific data structures.
* `FsWeb.Elk.Repository`: Elasticsearch / Logstash / Kibana data access layer.
* Unit test suites: `FsWeb.RepositoryTests`, `FsDashboard.ModelTests`, `FsWeb.Elk.RepositoryTests`.

### 4. Connectors (`Connector`)
Integration drivers for external monitoring systems:
* `Nagios`: `FSHelper.Nagios.Model`, `FSHelper.Nagios.Repository`, tests.
* `Scom`: `FSHelper.Scom.Model`, `FSHelper.Scom.Repository`, `Scom.CodeFirst.Models`, `Scom.SDKTests`, tests.
* `Netiq`: `FsHelper.Netiq.Model`, `FsHelper.Netiq.Repository`, `NetiqDbCodeFirst`, tests.
* `SiteScope`: `FsHelper.SiteScope.Model`, `FsHelper.SiteScope.Repository`, `SiteScope.Api.Debug`, tests.
* `Twm`: `FsHelper.Twm.Repository`, tests.
* `FsHelper.Repository.Singleton`: Shared singleton repository pattern implementation.

### 5. App Modules (`App.Modules`)
Tenant and feature-specific extensions:
* `FsWeb.WebApp.Modules`: Base module layer.
* `FsWeb.WebApp.Modules.Twm`: TWM integration module and tests.
* `FsWeb.WebApp.Modules.Fpg`: FPG integration module and tests.
* `FsWeb.WebApp.Modules.TstarTel`: TstarTel integration module and tests.

---

## Configuration Files

### `package.json`
Manages client build toolchain dependencies.

```json
{
  "name": "someProj",
  "version": "0.0.0",
  "devDependencies": {
    "bower": "~1.7.2"
  }
}
```
* Uses Bower (`~1.7.2`) to fetch front-end JavaScript and CSS packages.

### `WE-Palette.css`
Web Essentials visual palette configuration. Defines global color constants for application theme:
* Primary blues: `#2c77ba`, `#58B3F0`, `#C6E2EE`, `#1F98C7`, `#78C1DD`.
* Grayscale palette: `#000000` through `#FFFFFF`.

---

## Build Configurations

Solution supports standard multi-target Visual Studio platforms:
* Target profiles: `Debug`, `Release`, `MonoDebug`, `MonoRelease`.
* Target platforms: `Any CPU`, `Mixed Platforms`, `x86`.