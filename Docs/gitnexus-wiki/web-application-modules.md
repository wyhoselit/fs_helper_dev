# Web Application Modules

# Web Application Modules

NancyFX-based REST API modules for FS Web Dashboard. Provides admin UI, connector management, health/performance monitoring, and status data endpoints.

## Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                      NancyModule Base                           │
├─────────────────────────────────────────────────────────────────┤
│  AdminModule          │  ConfigurationModule                    │
│  ConnectorModule      │  FsDashboardModule                      │
├─────────────────────────────────────────────────────────────────┤
│  Api/* Modules        │  Connector/* Modules                    │
│  sdata/* Modules      │                                         │
└─────────────────────────────────────────────────────────────────┘
         │                    │                    │
         ▼                    ▼                    ▼
┌──────────────────┐ ┌──────────────────┐ ┌──────────────────┐
│ IWebAppRepository│ │IFsDashboardRepo  │ │  InMemoryCache   │
└──────────────────┘ └──────────────────┘ └──────────────────┘
```

## Module Categories

### Admin & Configuration
| Module | Route | Purpose |
|--------|-------|---------|
| `AdminModule` | `/admin` | Basic admin views (Index, Add, List) |
| `ConfigurationModule` | `/admin/configuration` | Configuration UI |
| `ConnectorModule` | `/admin/connector` | Connector management UI |

### API Modules (`/api/*`)
| Module | Route | Purpose |
|--------|-------|---------|
| `ApiFsConnectorModule` | `/api/fsconnector` | Connector status, cache management |
| `ApiFsDashboardConfigModule` | `/api/fsdashboard` | Dashboard config CRUD |
| `ApiHealthStateModule` | `/api/healthstate` | Health state queries with filtering/pagination |
| `ApiPerformanceModule` | `/api/performance` | Performance metrics with analysis |
| `ApiStatusModule` | `/api/status` | Status type definitions |

### Connector Modules (`/api/connector/*`)
| Module | Route | Connector Type |
|--------|-------|----------------|
| `NagiosModule` | `/api/connector/nagios` | Nagios |
| `NetiqModule` | `/api/connector/netiq` | NetIQ |
| `ScomModule` | `/api/connector/scom` | SCOM |
| `SitescopeModule` | `/api/connector/sitescope` | SiteScope |

All connector modules implement identical CRUD pattern:
- `GET /` - List all configs
- `GET /{id}` - Get single config
- `POST /` - Create config
- `DELETE /{id}` - Delete config
- `GET /{id}/configtest` - Test connection
- `GET /configtest` - Test ad-hoc config

### sdata Modules (`/sdata/*`)
Status data endpoints for dashboard widgets. Return `StatusDataItem` with pagination headers.

| Module | Route | Features |
|--------|-------|----------|
| `SDataAlertModule` | `/sdata/alert` | Top-N active/all alerts |
| `SDataFsConnectorModule` | `/sdata/fsConnector` | Connector state |
| `SDataHealthStateModule` | `/sdata/healthstate` | Health state + analysis views |
| `SDataPerformanceModule` | `/sdata/performance` | Performance + analysis views |
| `SDataDebugModule` | `/sdata/debug` | Delay endpoint for testing |

## Common Patterns

### Dependency Injection
All modules accept repositories via constructor:
```csharp
public ApiHealthStateModule(IFsDashboardRepository fsDbRepo, IWebAppRepository webAppRepo)
    : base("/api/healthstate")
```

### Side Menu Registration
Static `_menuAdded` flag prevents duplicate registration:
```csharp
static ApiHealthStateModule() { _menuAdded = false; }

if (!_menuAdded) {
    webAppRepo.SideMenus.AddMenu("FS Dashboard", "Healthstate", "/fsdashboard#/healthstate");
    _menuAdded = true;
}
```

### Request Binding
Uses Nancy's `this.Bind<T>()` for query/body binding:
```csharp
var filter = this.Bind<FsDbHealthStateFilter>();
var requestConfig = this.Bind<ApiRequestConfig>();
```

### Caching
`InMemoryCache` with 20-30 second TTL for repository calls:
```csharp
var stateView = _cacheData.GetOrSet(
    () => fsDbRepo.GetFsHealthStateViews(filter),
    $"GetFsHealthStateViews.{filter.ToJson()}",
    TimeSpan.FromSeconds(20));
```

### Pagination Response
Standard `X-Pagination` header via extension method:
```csharp
.WithHeader("X-Pagination",
    this.BindTo(new Dictionary<string, string>())
        .GetPaginationHeader(Request.Url, requestConfig, totalCount))
```

### Error Handling
Consistent `OperationStatus` wrapper with HTTP status codes:
```csharp
return Response.AsJson(
    OperationStatus.CreateFromException("Error message", ex),
    HttpStatusCode.InternalServerError);
```

## Key Dependencies

| Namespace | Purpose |
|-----------|---------|
| `Nancy` | Web framework, routing, model binding, negotiation |
| `log4net` | Logging |
| `Foreshow.Helper` | Extensions, JSON, cache, OperationStatus |
| `FsDashboard.Model.ViewModel` | View models (FsHealthStateView, FsPerformanceView, ApiRequestConfig, StatusDataItem) |
| `