# Release.Packages — FsWebApp.Elk

# Release.Packages — FsWebApp.Elk

## Purpose

FsWebApp.Elk provides logging infrastructure and admin dashboard UI for Foreshow Repository web applications. Contains log4net configurations, admin views, and interactive charting components.

## Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    FsWebApp.Elk Module                     │
├─────────────────────────────────────────────────────────────┤
│  ┌──────────────┐    ┌──────────────┐    ┌──────────────┐  │
│  │   Logging    │    │   Admin UI   │    │   Charts     │  │
│  │  (log4net)   │    │   (Razor)    │    │  (JS libs)   │  │
│  └──────────────┘    └──────────────┘    └──────────────┘  │
│         │                     │                   │        │
│         ▼                     ▼                   ▼        │
│  ┌──────────────┐    ┌──────────────┐    ┌──────────────┐  │
│  │ FSHelper     │    │ AdminLTE2    │    │ Chart.js     │  │
│  │ .config      │    │ Views        │    │ Flot         │  │
│  ├──────────────┤    ├──────────────┤    ├──────────────┤  │
│  │ FSWeb        │    │ Views/Admin  │    │ jQuery Knob  │  │
│  │ .config      │    │ Views/AdminLTE2│   │ Sparkline    │  │
│  ├──────────────┤    └──────────────┘    └──────────────┘  │
│  │ Assembly     │                                         │
│  │ Bindings     │                                         │
│  └──────────────┘                                         │
└─────────────────────────────────────────────────────────────┘
```

## Key Components

### Logging Configuration

**FSHelper.Log.config** — Helper library logging
- Console appender (INFO+)
- Rolling file appenders for ERROR, INFO, DEBUG levels
- 2MB max file size, 2-7 backup retention

**FSWeb.Log.config** — Main application logging
- Same appenders as FSHelper
- Additional SQLite adoNet appender (commented out)
- Internal debug tracing enabled via `<appSettings>`

**FsWeb.WebApp.Modules.dll.config** — Assembly binding redirects
- log4net: 2.0.8.0
- Newtonsoft.Json: 10.0.0.0
- System.Data.SQLite: 1.0.105.2
- Foreshow.Helper: 1.2017.17214.314

### Admin Views

Located in `Views/Admin/` and `Views/AdminLTE2/`:

| View | Purpose |
|------|---------|
| `index.cshtml` | Admin dashboard landing |
| `Add.cshtml` | Connector configuration form |
| `Detail.cshtml` | Connector detail view |
| `Form/Advanced.cshtml` | Advanced form elements (Select2, input masks, date pickers) |
| `Form/Editors.cshtml` | Text editors (CKEditor, WYSIHTML5) |
| `Examples/Register.cshtml` | Registration form example |
| `Charts/ChartJS.cshtml` | Chart.js visualizations |
| `Charts/Flot.cshtml` | Flot charts with real-time updates |
| `Charts/Inline.cshtml` | jQuery Knob and Sparkline widgets |

### Charting Libraries

**Chart.js** — Area, line, bar, pie, doughnut charts
- Configured via inline scripts in view pages
- Responsive canvas-based rendering

**Flot** — Interactive charts
- Real-time data updates via `jquery.flot.resize.js`
- Pie plugin for donut charts
- Categories plugin for bar charts

**jQuery Knob** — Circular gauges
- Tron-style rendering
- Configurable arc, thickness, colors

**Sparkline** — Inline mini-charts
- Pie, line, bar, discrete, bullet, box plot types
- Data from HTML attributes or JavaScript arrays

## Integration Points

### Logging Flow
```
Application Code → log4net (via config) → Console/File/SQLite
```

### Dashboard Scripts
Located in `Scripts/fsdashboard/`:
- `fsdbHealthStateController.js` — Health state rendering
- `fsdbPerformanceController.js` — Performance metrics
- `flot-data.js` — Flot chart data generation

### Dependencies
- NancyFX (Razor view engine)
- AdminLTE2 (CSS/JS assets)
- jQuery ecosystem (1.12.x baseline)
- Bootstrap 3

## Usage

### Enable Logging
```xml
<!-- In web.config -->
<appSettings>
  <add key="log4net.Internal.Debug" value="true"/>
</appSettings>
```

### Add Admin Route
```csharp
// In Nancy module
Get("/admin", _ => Response.AsView("Admin/index"));
Get("/admin/charts", _ => Response.AsView("AdminLTE2/Charts/ChartJS"));
```

### Initialize Charts
```javascript
// Chart.js
var ctx = document.getElementById('myChart').getContext('2d');
new Chart(ctx, { type: 'line', data: {...} });

// Flot
$.plot("#placeholder", [data], options);
```

## Notes

- SQLite appender disabled by default (uncomment in config to enable)
- All chart views include inline scripts; no external JS bundling
- AdminLTE2 assets served from `/adminlte2/` path
- Log files written to `Logs/` directory relative to app root