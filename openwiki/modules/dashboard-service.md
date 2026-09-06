---
type: Module Documentation
title: Dashboard & Web Modules (FsWebApp)
description: Self-hosted monitoring dashboard and REST API micro-service. Covers Topshelf hosting, NancyFx HTTP pipeline, hot-pluggable plugin architecture, and dashboard modules (FsDashboardModule, ConnectorModule, ConfigurationModule).
tags: [dashboard, web-service, nancyfx, topshelf, restful-api, monitoring-ui]
---

# Dashboard & Web Modules (`FsWebApp`)

## Overview
`FsWebApp` is the presentation and API layer of the Foreshow platform. It is a self-hosted Windows Service that aggregates data from messaging and telemetry tiers into a unified operations dashboard and REST API.

**Location**: `/FsWebApp/WebApp/FsWeb.WebApp/` and `/FsWebApp/Modules/`

## Technology Stack
- **Host**: **Topshelf** for painless Windows Service management (run as console app in debug, installable service in production).
- **HTTP Pipeline**: **NancyFx** — a lightweight, low-ceremony HTTP framework for .NET.
- **Dependency Injection**: **TinyIoC** (embedded in NancyFx).
- **Templating**: SuperSimpleViewEngine / Razor fallback for HTML dashboards.
- **JSON Serialization**: `Nancy.Serialization.JsonNet` or default `JavaScriptSerializer`.

## Application Lifecycle & Bootstrapping
`FsWebApp` uses a specialized `Bootstrapper` (`Core/Bootstrapper.cs`) derived from `DefaultNancyBootstrapper` to manage its lifecycle:

1. **Host Boot**: `Program.cs` configures the Topshelf `HostFactory`.
2. **Nancy Initialization**: `Bootstrapper.ApplicationStartup` is triggered.
3. **Module Discovery**: Nancy scans for all `NancyModule` classes.
4. **Hot-Plugging Plugins**: `NancyModuleHelper.GetModulesFromPlugins()` manually loads additional modules from the `/Plugins/` directory (see [Hot-Plugging Modules](#hot-plugging-modules)).
5. **Pipeline Configuration**: Injects common behaviors like request/response logging, stopwatch performance tracking, and global error handling (`pipelines.OnError`).

## Web Modules
Modules define the REST/HTML routes. Key modules in `/FsWebApp/Modules/FsWeb.WebApp.Modules/Modules/`:

### 1. `FsDashboardModule`
- **Prefix**: `/fsdashboard`
- **Purpose**: Serves the main dashboard HTML and aggregated metrics.
- **Key Routes**:
  - `GET /` — Returns the dashboard index view.
  - `GET /top-n` — Returns Top-N analysis views (Traffic, Alerts).

### 2. `ConnectorModule`
- **Prefix**: `/connector`
- **Purpose**: Provides status and manual triggering for SCOM, Nagios, and other IT connectors.
- **Key Routes**:
  - `GET /scom/health` — Returns current SCOM health state summary.
  - `GET /nagios/status` — Returns current Nagios service status summary.

### 3. `ConfigurationModule`
- **Prefix**: `/config`
- **Purpose**: Runtime application settings management. Handles Windows Registry and SQLite configuration updates.

## Hot-Plugging Modules
The platform supports extending the web interface without re-compiling the core host. The `Bootstrapper` identifies external DLLs in the `/Plugins/` folder and registers their Nancy modules:

```csharp
// In Bootstrapper.cs
var pluginsModules = NancyModuleHelper.GetModulesFromPlugins();
RegisterModules(container, pluginsModules);
```
This allows for domain-specific views (e.g., `TWM (Telecom) Modules`) to be added dynamically.

## Data Integration (`FsDashboardRepository`)
Web modules do not query databases directly. Instead, they interact with `FsDashboardRepository`, which acts as a Facade over:
- [Event Tracking & Telemetry (FET)](event-tracking.md) for real-time socket logs.
- [Connectors & Storage](connectors-storage.md) for SCOM/Nagios/SQLite persistent data.

## Configuration & Deployment
- **Port**: Configurable via `app.config` or registry (default 8888).
- **Hosting**:
  - Install as service: `FsWeb.WebApp.exe install`
  - Start service: `FsWeb.WebApp.exe start`
  - Uninstall: `FsWeb.WebApp.exe uninstall`

## References
- Core Host: `/FsWebApp/WebApp/FsWeb.WebApp/`
- Standard Modules: `/FsWebApp/Modules/FsWeb.WebApp.Modules/`
- Architecture: [ARCHITECTURE.md](../ARCHITECTURE.md#key-execution-flows) (Flow 3 & 4)
