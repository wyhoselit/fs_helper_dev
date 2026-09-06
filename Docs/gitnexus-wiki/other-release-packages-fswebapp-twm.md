# Other — Release.Packages-FsWebApp.Twm

# Release.Packages-FsWebApp.Twm Module Documentation

## Overview

The **FsWebApp.Twm** module implements a Data Collection Management System (DCMS) web application using Nancy framework with Angular.js frontend. Provides repository configuration management, cache monitoring, and DCMS endpoint administration.

## Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    FsWebApp.Twm Module                     │
├─────────────────────────────────────────────────────────────┤
│  ┌──────────────┐    ┌──────────────┐    ┌──────────────┐  │
│  │   Nancy      │    │   Angular    │    │   AutoMapper │  │
│  │   Routes     │◄──►│   Frontend   │◄──►│   Mapping    │  │
│  │              │    │              │    │              │  │
│  └──────────────┘    └──────────────┘    └──────────────┘  │
│         │                       │                   │      │
│         ▼                       ▼                   ▼      │
│  /twm/* endpoints      /Views/Twm/*         /sdata/twm/*   │
│  /dcms/* endpoints     /scripts/twm/*                     │
└─────────────────────────────────────────────────────────────┘
```

## Key Components

### Backend: Nancy Framework Endpoints

| Endpoint | Method | Purpose |
|----------|--------|---------|
| `/twm/repoConfig` | GET/POST | Repository configuration (cache settings) |
| `/twm/dcmssettings` | GET | DCMS endpoint settings |
| `/twm/dcmssave` | POST | Save DCMS configuration |
| `/twm/cachestatus` | GET | Cache status information |
| `/twm/cleancache` | GET | Clear application cache |
| `/sdata/twm/host` | GET | Host data API |
| `/sdata/twm/port` | GET | Port data API |
| `/sdata/twm/process` | GET | Process data API |
| `/sdata/twm/database` | GET | Database data API |
| `/sdata/twm/service` | GET | Service data API |
| `/sdata/twm/urlcheck` | GET | URL check data API |

### Frontend: Angular Application

#### Main Module: `app_twm`
**File:** `wwwroot/Scripts/TWM/app-twm.js`

Core Angular module with dependencies:
- `ngRoute` - Client-side routing
- `ngResource` - RESTful services
- `ngSanitize` - HTML sanitization
- `ui.bootstrap` - Bootstrap UI components
- `ngAnimate` - Animation support
- `app.fsweb` - Custom application module
- `xeditable` - Inline editing
- `mgcrea.ngStrap` - Bootstrap Strap directives
- `angular-loading-bar` - Loading progress bar

**Route Configuration:**
```javascript
$routeProvider.when("/", {
    controller: "twmRepoConfig",
    controllerAs: "vm",
    templateUrl: "/Views/Twm/repoConfig.html"
});
```

#### Controllers

**1. `twmRepoConfig`** - Repository Configuration Controller
**File:** `wwwroot/Scripts/TWM/twmRepoConfig.js`

Responsibilities:
- Load/save repository configuration
- Display cache statistics
- Clean cache on demand
- Auto-refresh cache status every 60 seconds

Key properties:
- `vm.repoConfig` - Repository settings object
- `vm.cacheInfo` - Cache status array
- `vm.cacheTotal` - Total cache count

Key methods:
- `vm.ReloadCache()` - Fetch cache status
- `vm.cleanCache()` - Clear application cache
- `vm.updateConfig()` - Save configuration changes

**2. `twmDcmsController`** - DCMS Settings Controller
**File:** `wwwroot/Scripts/TWM/twmDcmsController.js`

Responsibilities:
- Manage DCMS endpoint configurations
- CRUD operations for DCMS settings
- Auto-refresh data every 60 seconds

Key properties:
- `$scope.ApiSettings` - Array of DCMS configurations
- `vm.errorState` - Error tracking object
- `vm.errorMessage` - Error message string

Key methods:
- `vm.ReloadDcmsSetting()` - Load DCMS settings
- `$scope.saveDcms(data, id)` - Save individual DCMS config
- `$scope.removeDcms(item)` - Delete DCMS config
- `$scope.addDcms()` - Add new DCMS entry

### Views

#### Main View: `Views/Twm/index.cshtml`
Entry point for TWM module. Contains API endpoint listing with links to:
- CSV exports
- JSON exports
- Mapping configurations

#### DCMS View: `Views/TwmDcms/index.cshtml`
Similar to main view but with target="_blank" on API links.

#### Configuration View: `Views/Twm/repoConfig.html`
Main configuration interface with:
- Cache minute input (editable)
- Cache total display
- Clean cache button
- DCMS settings table

## Data Flow

### Configuration Flow
```
User Action          HTTP Request         Backend           Response
─────────────        ────────────         ───────           ─────────
Edit cache minutes   POST /twm/repoConfig Update config    JSON response
Save config          POST /twm/repoConfig Persist changes  Updated object
Clean cache          GET /twm/cleancache  Clear cache       New cache state
```

### DCMS Settings Flow
```
Page Load            HTTP Request         Backend           Response
─────────────        ────────────         ───────           ─────────
View DCMS list       GET /twm/dcmssettings Return settings  Array of configs
Edit DCMS            PUT/POST /twm/dcmssave Update setting  Updated config
Delete DCMS          DELETE /twm/dcmssave/id Remove entry   Confirmation
Add DCMS             Client-side        Push to array     New entry form
```

## AutoMapper Integration

Module uses AutoMapper for object-to-object mapping:

**Key Interfaces:**
- `IMapper` - Main mapping interface
- `IConfigurationProvider` - Configuration access
- `IMappingExpression<TSource, TDestination>` - Mapping configuration

**Common Operations:**
```csharp
// Create mapping
CreateMap<Source, Destination>();

// Map object
mapper.Map<Destination>(source);

// Map to existing
mapper.Map(source, destination);

// Project to LINQ
ProjectTo<Destination>(queryable);
```

**Configuration Validation:**
```csharp
// Validate all mappings
configuration.AssertConfigurationIsValid();

// Validate specific profile
configuration.AssertConfigurationIsValid<TProfile>();
```

## Configuration

### Assembly Binding Redirects
**File:** `FsWeb.WebApp.Modules.Twm.dll.config`

Redirects for:
- `Newtonsoft.Json` 0.0.0.0-9.0.0.0 → 9.0.0.0
- `SQLite.CodeFirst` 0.0.0.0-1.3.0.17 → 1.3.0.17

### Sample Data
**File:** `wwwroot/dcms/ap.json`

Sample DCMS configuration data structure:
```json
{
  "0": {
    "SN": "371",
    "INSTANCE": "DCMS_WEB1",
    "HOSTNAME": "R910DCMS",
    "ADM1": "James4Lin",
    "ADM1_PHONE": "09????????",
    "ADM2": "StacyLin",
    "ADM2_PHONE": "09????????",
    "DATA_DT": "2015-03-23"
  }
}
```

## Integration Points

### External Dependencies
- **Nancy Framework** - HTTP request handling
- **Angular.js 1.x** - Frontend framework
- **Bootstrap 3** - UI styling
- **AutoMapper** - Object mapping
- **xeditable** - Inline editing
- **Angular UI Bootstrap** - UI components

### Data Sources
- `/sdata/twm/*` endpoints provide structured data
- DCMS endpoints return JSON/CSV data
- Cache status from in-memory storage

## Error Handling

Both controllers implement consistent error handling:
```javascript
vm.alertDisplay({
    title: "Error Title",
    message: "Error details",
    status: false  // false = danger, true = info
});
```

Error states tracked in:
- `vm.errorState` - Full error object
- `vm.errorMessage` - Human-readable message

## Cache Management

Automatic cache refresh every 60 seconds via `$timeout`:
```javascript
$timeout(function () {
    vm.ReloadCache();
}, 60000);
```

Manual cache clean via button click:
```javascript
vm.cleanCache();
```