# Other — FSWebApp.Releases-FsWebApp.TWM

# FSWebApp.Releases-FsWebApp.TWM Module Documentation

## Overview

The **FSWebApp.Releases-FsWebApp.TWM** module provides OPC UA type definitions for TopView visualization components within the FSWebApp application. This module defines structured data models for displaying top-N analysis views, health states, and performance metrics in industrial monitoring dashboards.

## File Location

```
FSWebApp.Releases/FsWebApp.TWM/InstallPackage/FsWebApp/App_Data/Types/TopView.xml
```

## Purpose

This module serves as the OPC UA type definition layer for TopView components, enabling:
- Standardized data structures for dashboard visualization
- Consistent naming conventions for top-N analysis items
- Hierarchical organization of monitoring data points
- Integration with OPC UA client applications

## Key Components

### TopView Object Type

Root object type containing 20 top-ranked items (Top0 through Top19), each with standardized properties:

| Property | Data Type | Description |
|----------|-----------|-------------|
| `Title` | String | View title |
| `TopNArray` | Array | Multi-dimensional array for top-N data |

### TopNItem Structure (Top0-Top19)

Each top item contains:

| Property | Data Type | Description |
|----------|-----------|-------------|
| `AlertState` | String | Current alert status (default: "Gray") |
| `Description` | String | Item description |
| `DisplayName` | String | User-friendly display name |
| `ModificationTime` | DateTime | Last modification timestamp |
| `Url` | String | Associated URL/link |
| `Value` | Int32 | Current numeric value |
| `Visibility` | Int32 | Visibility state (0=Collapsed, 1=Expanded) |

### TopNAnalysisView Subtype

Extends TopView with analytical capabilities:

| Property | Data Type | Description |
|----------|-----------|-------------|
| `AlertState` | String | Analysis view alert state (default: "LimeGreen") |
| `AlertSummary_*` | Int32 | Alert statistics (Critical, Warning, Unknown, OffLine, OnLine counts and percentages) |
| `AnalysisValue_*` | Double | Statistical analysis (Avg, Min, Max, Median, FirstQuartile, ThirdQuartile, InterQuartileRange) |
| `MaintenanceCount` | Int32 | Maintenance operation count |
| `TotalCount` | Int32 | Total item count |
| `LastUpdateTime` | DateTime | Last update timestamp |

### TopNAnalysisGroupView Subtype

Nested view for grouped top-N analysis with individual item properties:

| Property | Data Type | Description |
|----------|-----------|-------------|
| `TopX_1_*` | Various | Individual item properties (AlertState, DisplayName, ModificationTime, Value, Visibility) |

## Data Type References

The module uses OPC UA standard node IDs:
- `12;0;i` - Int32
- `13;0;i` - DateTime
- `70082;2;i` - String (multi-dimensional)

## Integration Points

### JavaScript Controllers

The module integrates with client-side controllers:

**fsdbHealthStateController.js**
```javascript
// Key functions
idealTextColor() → getRGBComponents()
renderedAlert() → idealTextColor()
renderTextBox() → formatXml()
renderedHealth() → idealTextColor()
DirectValue() → idealTextColor()
ApiData() → unescape()
```

**fsdbPerformanceController.js**
```javascript
// Key functions
idealTextColor() → getRGBComponents()
renderedAlert() → idealTextColor()
renderedHealth() → idealTextColor()
renderedValue() → idealTextColor()
DirectValue() → idealTextColor()
ApiData() → unescape()
```

### Visualization Components

**flot-data.js** (wwwroot/Scripts/flot-data.js)
```javascript
// Plotting functions
doPlot() ← flot-data.js
getRandomData() ← flot-data.js
plot() ← flot-data.js
```

## Architecture Flow

```
OPC UA Server
    ↓
TopView.xml (Type Definitions)
    ↓
FSWebApp Client
    ↓
JavaScript Controllers
    ↓
Visualization Layer (Flot charts)
    ↓
User Dashboard
```

## Usage Patterns

### Accessing Top View Data

```javascript
// Retrieve TopView instance
var topView = session.readNode("ns=2;s=TopView");

// Access individual top items
var top0Value = topView.Top0_Value;
var top0Visibility = topView.Top0_Visibility;
```

### Reading Analysis Data

```javascript
// Access analysis view
var analysisView = topView.TopNAnalysisView;

// Read statistical data
var avgValue = analysisView.AnalysisValue_Avg;
var criticalCount = analysisView.AlertSummary_CriticalCount;
```

## Configuration Notes

- Visibility states: `0` = Collapsed, `1` = Expanded
- Alert states use color names: "Gray", "LimeGreen"
- Default values initialized to zero/empty
- Modification times auto-updated on value changes

## Dependencies

- OPC UA .NET Standard Stack
- jQuery (for templating via `unescape`)
- Flot charting library (for visualization)

## Maintenance Considerations

- Adding new TopN items requires updating both TopView and TopNAnalysisView
- Alert state descriptions should remain consistent ("Gray" for normal, "LimeGreen" for active)
- Visibility descriptions provide UI hints ("Collapsed" or empty for default)