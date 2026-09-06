# Other — FSWebApp.Releases-FsWebApp

# Module: FSWebApp.Releases - TopView Data Schema

## Purpose
Defines XML-based data structures for dashboard visualization. Maps backend telemetry (TopN, Health, Performance) to frontend UI components.

## Data Structure
`TopView.xml` acts as a schema definition for OPC-UA style nodes. Each `ExportDataItem` represents a UI-bound property.

### Key Components
*   **TopView**: Root container for dashboard items.
*   **TopNAnalysisView**: Aggregated metrics (Alert counts, Percentages, Quartiles).
*   **TopNAnalysisGroupView**: Indexed data points (Top0_1, Top1_1, etc.) for grouped display.

## Architecture
The module provides the data contract consumed by `fsdbHealthStateController.js` and `fsdbPerformanceController.js`.

```mermaid
graph TD
    XML[TopView.xml] --> Schema[Data Contract]
    Schema --> HC[fsdbHealthStateController]
    Schema --> PC[fsdbPerformanceController]
    HC --> UI[Dashboard UI]
    PC --> UI
```

## Integration
*   **Controllers**: `fsdbHealthStateController.js` and `fsdbPerformanceController.js` parse these nodes to render dynamic UI elements.
*   **Formatting**: `formatXml` (in `fsdbHealthStateController.js`) processes raw XML nodes for display.
*   **Styling**: `idealTextColor` and `getRGBComponents` calculate dynamic colors based on `AlertState` values defined in the XML.

## Data Flow
1.  **Fetch**: `ApiData` retrieves node values.
2.  **Transform**: `unescape` (via `jQuery.tmpl.js`) sanitizes data.
3.  **Render**: Controllers map `Value`, `Visibility`, and `AlertState` to DOM elements.