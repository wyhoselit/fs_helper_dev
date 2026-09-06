# Other — Release.Packages-FsWebApp

# Module: Release.Packages-FsWebApp

## Purpose
Define data structures for dashboard visualization. Maps OPC UA node data to UI components for "Top N" performance and health monitoring.

## Data Architecture
Module uses XML schemas to define hierarchical data models. These models act as contracts between backend OPC UA data sources and frontend JavaScript controllers.

### Key Types
*   **TopView**: Root container for top-performing items. Contains `TopNArray` and individual `Top[X]` data items (Title, Url, Value, Visibility, AlertState).
*   **TopNAnalysisView**: Aggregated metrics (counts/percentages for Critical, Warning, Information, Offline, Unknown).
*   **TopNAnalysisGroupView**: Grouped performance metrics for specific subsets of nodes.

## Frontend Integration
Controllers consume these definitions to render dynamic UI elements.

### Controller Logic
*   **`fsdbHealthStateController.js`**: Manages health status rendering. Uses `idealTextColor` to calculate contrast based on `AlertState` (e.g., "LimeGreen").
*   **`fsdbPerformanceController.js`**: Manages performance metrics. Uses `renderedValue` and `ApiData` to fetch and format node values.

### Visualization Flow
```mermaid
graph TD
    XML[TopView.xml] --> Controller[fsdbController]
    Controller --> API[ApiData]
    API --> Render[UI Components]
    Render --> Color[idealTextColor]
```

## Key Components
*   **`idealTextColor`**: Utility function in both health and performance controllers. Calculates RGB components to ensure text readability against dynamic background colors.
*   **`formatXml`**: Used by `renderTextBox` to parse and display raw data items.
*   **`flot-data.js`**: Handles chart rendering via `doPlot` and `plot` functions, consuming data processed by controllers.

## Data Mapping
Each `ExportDataItem` maps a `NodeId` to a `BrowseName`. 
*   **ValueRank -1**: Scalar data.
*   **ValueRank -2**: Array data (e.g., `TopNArray`).
*   **DataType 12**: String/Text.
*   **DataType 13**: DateTime (ModificationTime/LastUpdate).