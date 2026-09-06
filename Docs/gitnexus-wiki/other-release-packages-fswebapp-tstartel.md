# Other — Release.Packages-FsWebApp.TstarTel

# Release.Packages-FsWebApp.TstarTel Module

## Purpose

UI view for TstarTel system monitoring dashboard. Renders AngularJS-based interface exposing system metrics via REST API endpoints.

## File Location

`Release.Packages/FsWebApp.TstarTel/Views/sdata/TstarTel/index.cshtml`

## Architecture

Single-page application using:
- **NancyFx** - View engine host
- **AngularJS** (`ng-app="app_tstartel"`) - Client-side framework
- **Bootstrap** - CSS styling

## Key Components

### View Structure

```
ng-app="app_tstartel"
├── content-header
│   ├── h1 (title)
│   └── breadcrumb
└── content
    ├── ng-view (dynamic views)
    └── API endpoint list
```

### API Endpoints Exposed

| Endpoint | Description | Formats |
|----------|-------------|---------|
| `/sdata/tstartel/cpu` | CPU metrics | CSV, JSON |
| `/sdata/tstartel/mem` | Memory metrics | CSV, JSON |
| `/sdata/tstartel/disk` | Disk metrics | CSV, JSON |
| `/sdata/tstartel/posfos` | POS/FOS data | CSV, JSON |
| `/sdata/tstartel/estore` | E-store data | CSV, JSON |

## Integration Points

**Incoming:**
- Nancy routing: `/sdata/tstartel` → this view
- Requires `app_tstartel` AngularJS module defined elsewhere

**Outgoing:**
- Static asset requests for CSS/JS (Bootstrap, AngularJS, UI libraries)
- API data fetches via HTTP GET to `/sdata/tstartel/*` endpoints

## Dependencies

- Nancy.ViewEngines.Razor
- AngularJS (external CDN/library)
- Bootstrap CSS
- Font Awesome icons

## Notes

- No server-side logic; pure view template
- Data retrieval handled by client-side AngularJS
- CSV export uses `?pagesize=3000` parameter for large datasets