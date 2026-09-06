# FsWebApp — WebApp

# FsWebApp — WebApp Module Documentation

## Purpose

FsWebApp — WebApp implements a self-hosted NancyFX web application for managing ELK (Elasticsearch, Logstash, Kibana) configurations. The module provides:

- HTTP API endpoints for ELK configuration management
- Web UI for configuration administration
- CSV export capability for data export
- Self-hosted HTTP service with Windows service support via Topshelf
- Plugin architecture for extensibility

## Architecture Overview

```mermaid
graph TD
    A[Program.cs] --> B[Bootstrapper.cs]
    A --> C[NancySelfHostService.cs]
    B --> D[CsvProcessor.cs]
    B --> E[CustomJsonSerializer.cs]
    B --> F[RazorConfig.cs]
    B --> G[JsonRegistration.cs]
    C --> H[NancyHost]
    B --> I[Modules]
    I --> J[IndexModule.cs]
    I --> K[ElkConfigModule.cs]
    I --> L[ApiConfigurationModule.cs]
    I --> M[ApiElkConfigModule.cs]
    I --> N[AdminLTE2Module.cs]
    I --> O[sbSampleModule.cs]
    B --> P[Repositories]
    P --> Q[IWebAppElkRepository]
    P --> R[IWebAppRepository]
```

## Key Components

### Bootstrapper.cs

Main Nancy bootstrapper extending `DefaultNancyBootstrapper`. Configures:

- **Dependency Injection**: Registers repositories, serializers, and services in TinyIoC container
- **Content Negotiation**: Adds CSV processor for CSV responses
- **Request Pipeline**: Adds request/response logging, performance timing, CORS headers
- **Static Content**: Serves files from `wwwroot` directory
- **Diagnostics**: Enables Nancy diagnostics endpoint at `/_Nancy` with password protection

```csharp
// Register core services
container.Register<IWebAppElkRepository>((c, p) => webAppElkRepo);
container.Register<IWebAppRepository>((c, p) => webAppRepo);
container.Register(typeof(ILog), (c, p) => LogManager.GetLogger(typeof(Bootstrapper)));
```

### NancySelfHostService.cs

Wrapper for Nancy self-hosting. Provides:

- `Start()`: Initializes and starts NancyHost on configured URL
- `Stop()`: Gracefully stops the host
- Error handling with OperationStatus return values

### Program.cs

Entry point supporting two modes:

1. **Console Mode**: Command-line arguments for service management
   - `install`: Install as Windows service
   - `uninstall`: Remove Windows service
   - `--help`: Display usage information

2. **GUI Mode**: Windows Forms configuration dialog when no args provided

### Configuration (WebAppConfig.cs)

Manages application settings:

- `Host`: Server hostname/IP
- `Port`: HTTP port number
- `ConfigFile`: JSON configuration file path
- `ConfigFolder`: Configuration directory
- Service metadata (name, display name, description)

Configuration persisted to Windows Registry under `HKLM\SOFTWARE\FsWebAppElk`.

### CSV Export (CsvProcessor.cs, CsvSerializer.cs, CsvResponse.cs)

Content negotiation pipeline for CSV responses:

1. **CsvProcessor**: Matches `text/csv` media type requests
2. **CsvSerializer**: Converts objects to CSV using ServiceStack.Text
3. **CsvResponse**: Wraps serialized CSV data in HTTP response

Usage:
```
GET /api/config/SideMenus Accept: text/csv
GET /api/config/SideMenus.csv
```

### CustomJsonSerializer.cs

Newtonsoft.Json serializer with:

- CamelCase property names
- Indented formatting
- Reference loop handling (ignore)
- String enum conversion

### RazorConfig.cs

Razor view engine configuration:

- Auto-includes model namespaces
- Default namespaces: `Nancy.Validation`, `System.*`, `FsWeb.Models`, `Foreshow.Helper`

## API Endpoints

### IndexModule.cs

| Route | Method | Description |
|-------|--------|-------------|
| `/` | GET | Root redirect |
| `/fsconnector` | GET | Connector state (placeholder) |
| `/webAppConfig` | GET | Configuration form view |
| `/home` | GET | Home page view |

### ElkConfigModule.cs

| Route | Method | Description |
|-------|--------|-------------|
| `/Admin/elkconfig` | GET | ELK configuration management UI |

### ApiConfigurationModule.cs

| Route | Method | Description |
|-------|--------|-------------|
| `/api/config/SideMenus` | GET | Combined side menus from both repositories |
| `/api/config` | GET | All ELK configurations (view) |
| `/api/config` | PUT | Save configuration |

### ApiElkConfigModule.cs

| Route | Method | Description |
|-------|--------|-------------|
| `/api/config/elkconfig` | GET | All ELK configurations |
| `/api/config/elkconfig` | POST | Create/update configuration |
| `/api/config/elkconfig` | DELETE | Delete configuration |

## Repository Integration

```csharp
// Configured in Bootstrapper.ConfigureApplicationContainer
var webAppElkRepo = new WebAppElkRepository(NancyConfigHelper.GetWebAppDbPath);
var webAppRepo = new WebAppRepository(NancyConfigHelper.GetWebAppDbPath);
_fsdbRepo = new FsDashboardRepository(webAppRepo);
```

Repositories provide:
- `IWebAppElkRepository`: ELK-specific configuration storage
- `IWebAppRepository`: General web application configuration
- `FsDashboardRepository`: Dashboard data aggregation

## Logging Configuration

Two log4net configuration files:

### FSWeb.Log.config
- Console appender (INFO+)
- Rolling file appenders (DEBUG, INFO, ERROR levels)
- SQLite appender (commented out)

### FSHelper.Log.config
- Simpler configuration for helper library
- Rolling file appenders with date patterns

## Static Content

Served from `wwwroot/`:
- CSS: `css/fswebapp.css`
- JavaScript: `Scripts/*.js`
- Images: `imgs/fs_logo.png`
- Views: `Views/*.cshtml`

## Plugin Architecture

Modules auto-discovered from plugins:

```csharp
var pluginsModules = NancyModuleHelper
    .GetModulesFromPlugins()
    .Where(w => newModules.All(m => m.ModuleType.FullName != w.ModuleType.FullName))
    .ToList();
```

Registered via:
```csharp
NancyModuleHelper.GetPluginRegistrations()
    .ToList()
    .ForEach(x => container.Register(x));
```

## Service Management

### Installation
```bash
# Run as Administrator
fsWeb.WebApp.exe install
```

### Uninstallation
```bash
# Run as Administrator
fsWeb.WebApp.exe uninstall
```

### TopshelfInstaller.cs
Provides programmatic install/uninstall:
- `Install()`: Starts process with elevated privileges
- `Uninstall()`: Stops and removes service

## CORS Configuration

Applied to all responses:
```csharp
ctx.Response.WithHeader("Access-Control-Allow-Origin", "*")
    .WithHeader("Access-Control-Allow-Methods", "POST,GET")
    .WithHeader("Access-Control-Allow-Headers", "Accept, Origin, Content-type");
```

## Performance Monitoring

Request timing via pipeline hooks:
```csharp
pipelines.BeforeRequest += StopWatchStart;  // Starts Stopwatch
pipelines.AfterRequest += StopWatchStop;    // Logs elapsed ms
```

Output format:
```
Request: /api/config [query] [15 ms]
```

## Dependencies

- **NancyFX 1.4.4**: Web framework
- **Nancy.Hosting.Self 1.4.1**: Self-hosting
- **Nancy.Serialization.JsonNet 1.4.1**: JSON support
- **Nancy.ViewEngines.Razor 1.4.3**: Razor views
- **ServiceStack.Text 4.5.12**: CSV serialization
- **log4net 2.0.8**: Logging
- **Topshelf 4.0.0**: Windows service hosting
- **EntityFramework**: Data access

## Build Output

Post-build events:
- Copy `wwwroot`, `App_Data`, `Views` to output
- Move assemblies to `FsLibs` subdirectory
- Deploy to `Release.Packages/FsWebApp.Elk`
- Create installation package in `FSWebApp.Releases`