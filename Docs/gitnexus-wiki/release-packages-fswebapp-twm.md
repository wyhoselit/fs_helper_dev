# Release.Packages — FsWebApp.Twm

# FsWebApp.Twm Module

TWM (Third-party Web Monitoring) module for Foreshow WebApp. Provides UI and API endpoints for managing DCMS (Data Center Management System) configuration and data feeds.

## Purpose

Central configuration panel for TWM data sources. Administrators manage cache settings, define DCMS endpoints, and view cached data counts. Module serves JSON/CSV data feeds for external monitoring systems.

## Key Components

### Frontend (AngularJS)
- **`app-twm.js`** - Main Angular module setup
  - Configures routes (`/` → `twmRepoConfig`)
  - Adds `ngConfirmClick` directive for delete confirmations
  - Sets x-editable theme to Bootstrap 3
- **`twmRepoConfig.js`** - Controller for repository settings
  - Manages cache duration (`cacheminute`)
  - Displays cache count and cleanup function
  - Polls cache status every 60 seconds
- **`twmDcmsController.js`** - Controller for DCMS endpoints
  - CRUD operations for DCMS URL configurations
  - Tracks retry counts, last update times, error messages
  - Auto-refreshes data every 60 seconds

### Views (Nancy Razor)
- **`Views/Twm/index.cshtml`** - Main TWM landing page
- **`Views/TwmDcms/index.cshtml`** - DCMS configuration page (near duplicate)
- **`Views/Twm/repoConfig.html`** - Embedded Angular template for settings panel

### Static Data Files
- **`wwwroot/dcms/*.json`** - Sample DCMS data (host, database, ap)
  - Used for mapping examples
  - Contains placeholder contact info

### Configuration
- **`FsWeb.WebApp.Modules.Twm.dll.config`** - Assembly binding redirects
  - Newtonsoft.Json v9.0.0.0
  - SQLite.CodeFirst v1.3.0.17

## API Endpoints

Module provides these data feeds at `/sdata/twm/`:

| Endpoint | Formats | Mapping |
|----------|---------|---------|
| `/host` | CSV, JSON | `/dcms/mappings/host.csv` |
| `/port` | CSV, JSON | `/dcms/mappings/port.csv` |
| `/process` | CSV, JSON | `/dcms/mappings/process.csv` |
| `/database` | CSV, JSON | `/dcms/mappings/database.csv` |
| `/service` | CSV, JSON | `/dcms/mappings/service.csv` |
| `/urlcheck` | CSV, JSON | `/dcms/mappings/urlcheck.csv` |

CSV endpoints accept `pagesize` parameter (default shown as 3000).

## Backend Integration Points

Module expects these backend endpoints (not in provided code):

- `GET /twm/repoConfig` - Retrieve cache configuration
- `POST /twm/repoConfig` - Update configuration
- `GET /twm/cachestatus` - Get cache item count and details
- `GET /twm/cleancache` - Clear all cached data
- `GET /twm/dcmssettings` - List DCMS endpoint configurations
- `POST /twm/dcmssave` - Create/update DCMS endpoint
- `DELETE /twm/dcmssave/{id}` - Remove DCMS endpoint

## Data Flow

```mermaid
graph LR
    A[Admin User] --> B[TWM UI Pages]
    B --> C[Angular Controllers]
    C --> D[Backend API Calls]
    D --> E[DCMS Data Sources]
    E --> F[Cache Layer]
    F --> G[/sdata/twm/ Feeds]
    G --> H[External Monitoring]
```

## Dependencies

- **Nancy.ViewEngines.Razor** - View rendering
- **AngularJS 1.x** with modules:
  - `ngRoute`, `ngResource`, `ngSanitize`
  - `ui.bootstrap`, `ngAnimate`
  - `xeditable`, `ngStrap`, `angular-loading-bar`
- **Newtonsoft.Json v9** - JSON serialization
- **SQLite.CodeFirst v1.3** - Database schema

## Security Notes

- No authentication visible in frontend code
- DCMS URLs editable without validation
- Delete operations use confirmation dialog
- Phone numbers masked in sample data

## Common Operations

### Update Cache Duration
1. Navigate to TWM Settings
2. Edit "Cache in Minutes" value
3. Save triggers `POST /twm/repoConfig`

### Add DCMS Endpoint
1. Click "Add DCMS" button
2. Enter URL, set Active checkbox
3. Save creates `POST /twm/dcmssave`

### Clear Cache
Click "Clean MEM Cache" link, calls `GET /twm/cleancache`

### Export Data
Use links in API List section for CSV/JSON downloads

## Maintenance

- Cache auto-refreshes every 60 seconds
- Error messages display in DCMS table
- Retry counts track failed fetches
- Version number displays in UI header

## Known Issues

- Two nearly identical view files (`Twm/index.cshtml` and `TwmDcms/index.cshtml`)
- Sample JSON files contain duplicate keys (object "3" appears twice in `ap.json`)
- Phone numbers placeholder format may need updating
- No input validation on DCMS URL format