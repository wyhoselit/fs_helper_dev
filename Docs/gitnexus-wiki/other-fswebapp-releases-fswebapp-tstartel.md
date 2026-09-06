# Other — FSWebApp.Releases-FsWebApp.TstarTel

# Module: FsWebApp.TstarTel.TopView

## Purpose
Define OPC UA data structures for dashboard visualization. Maps backend telemetry to UI components (TopN lists, health states, alert summaries).

## Data Structure
XML schema defines hierarchical nodes for UI binding.

### Key Components
*   **TopView**: Root container for telemetry items.
*   **TopNArray**: Array-based data storage for ranked metrics.
*   **TopNAnalysisView**: Aggregated statistics (counts, percentages, quartiles).
*   **TopNAnalysisGroupView**: Grouped sub-metrics for drill-down analysis.

## Architecture
```mermaid
graph TD
    TV[TopView] --> TNA[TopNArray]
    TV --> TNAV[TopNAnalysisView]
    TNAV --> TNAGV[TopNAnalysisGroupView]
```

## Integration
*   **Controllers**: `fsdbPerformanceController.js` and `fsdbHealthStateController.js` consume these nodes.
*   **Rendering**: `renderedHealth` and `renderedAlert` functions use `idealTextColor` to style UI based on node values.
*   **Data Flow**: XML definitions map to `ApiData` calls. `jQuery.tmpl.js` handles template rendering via `unescape`.

## Maintenance
*   **Schema**: Changes to `TopView.xml` require corresponding updates in JS controllers.
*   **Styling**: Alert states (e.g., `LimeGreen`, `Gray`) are hardcoded in XML values; update here to change UI defaults.