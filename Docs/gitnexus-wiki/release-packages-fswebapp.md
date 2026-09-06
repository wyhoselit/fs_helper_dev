# Release.Packages — FsWebApp

# Release.Packages — FsWebApp

Web UI and dashboard for Foreshow Repository. Use Nancy framework with Razor view engine.

## Logging Configuration

Module use log4net. Two primary configs:

*   **FSHelper.Log.config**: Log settings for helper library.
*   **FSWeb.Log.config**: Log settings for web application.

### Appenders
*   **Console**: INFO level and up.
*   **RollingFile**: Separate files for `Error`, `Info`, and `Debug`.
    *   Path: `Logs\.log` (prefixed by level/date).
    *   Max size: 2MB.
    *   Retention: 1-7 days depending on level.
*   **AdoNet (SQLite)**: Log to `Logs\FsWeblog4net.db`. 
    *   `ponytail:` Commented out in `root`. Uncomment to enable DB logging.
    *   Capture: Exception, StackTrace, User, Request context.

## View Structure

Views use AdminLTE2 template. Located in `Views/`.

*   **Admin/**: Connector configuration and management.
    *   `index.cshtml`: Main settings list.
    *   `Add.cshtml`: Form for new connectors.
    *   `Detail.cshtml`: Specific connector config.
*   **AdminLTE2/**: UI components.
    *   `Charts/`: ChartJS, Flot, and Sparkline implementations.
    *   `Form/`: Advanced elements, Select2, and Editors (CKEditor/WYSIHTML5).

## Client-Side Logic

Controllers in `Scripts/fsdashboard/` handle data rendering and health monitoring.

### Health & Performance Controllers
`fsdbHealthStateController.js` and `fsdbPerformanceController.js` share logic patterns:

*   **idealTextColor**: Calculate black/white text overlay based on background RGB. Call `getRGBComponents`.
*   **ApiData**: Fetch remote data. Use `unescape` via `jQuery.tmpl.js`.
*   **renderTextBox**: Display data. Call `formatXml` for readable output.

### Visualization
*   **flot-data.js**: Manage real-time charts. Use `getRandomData` for live updates. Call `plot` to refresh canvas.
*   **Inline Charts**: Use `jquery.knob.js` and `jquery.sparkline.min.js` for small-scale metrics.

## Assembly Binding

`FsWeb.WebApp.Modules.dll.config` manage dependency versions. 
*   **SQLite**: Redirect to `1.0.105.2`.
*   **log4net**: Redirect to `2.0.8.0`.
*   **Newtonsoft.Json**: Redirect to `10.0.0.0`.

## Data Flow

```mermaid
graph TD
    API[External API] --> JS[JS Controllers]
    JS --> Razor[Nancy Razor Views]
    Razor --> UI[AdminLTE2 Dashboard]
    UI --> Log[log4net]
    Log --> File[Rolling Files]
    Log --> DB[SQLite DB]
```

→ skipped: Auth middleware, add when multi-user access required.
→ skipped: Absolute path config, add when deploying to non-standard IIS paths.