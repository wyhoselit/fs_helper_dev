# Other — FSWebApp.Releases-FsWebApp.Fpg

# FSWebApp.Releases-FsWebApp.Fpg Module Documentation

## Overview

This module defines OPC UA type definitions for dashboard visualization components. It exports XML schema definitions for `TopView` and `TopNAnalysisView` types used in the FSWebApp dashboard system.

## Key Components

### TopView Type

Main dashboard view container with 20 top-level items (Top0-Top19).

**Core Data Items:**
- `Title` - View title (string)
- `TopNArray` - Array of top N items (ValueRank=-2 indicates array)

**Per-Item Properties (Top0-Top19):**
- `DisplayName` - Item display name
- `Description` - Item description
- `Url` - Navigation URL (string type 70082)
- `Value` - Current value (int32)
- `AlertState` - Alert status (default: "Gray")
- `Visibility` - Visibility state (0=collapsed, 1=visible)
- `ModificationTime` - Last update timestamp (datetime)

### TopNAnalysisView Type

Analysis view for aggregated metrics.

**Alert Summary Metrics:**
- `AlertSummary_CriticalCount/Percent`
- `AlertSummary_WarningCount/Percent`
- `AlertSummary_OnLineCount/Percent`
- `AlertSummary_OffLineCount/Percent`
- `AlertSummary_UnKnownCount/Percent`
- `TotalCount`

**Analysis Statistics:**
- `AnalysisValue_Avg`, `Min`, `Max`, `Median`
- `AnalysisValue_FirstQuartile`, `ThirdQuartile`, `InterQuartileRange`
- `MaintenanceCount`
- `LastUpdateTime`

### TopNAnalysisGroupView Type

Nested view containing grouped top items with `_1` suffix pattern (Top0_1 through Top19_1).

## Integration Points

**Frontend Controllers:**
- `fsdbHealthStateController.js` - Uses `idealTextColor()` for color contrast
- `fsdbPerformanceController.js` - Uses `idealTextColor()` for value rendering

**JavaScript Dependencies:**
- `Scripts/Libs/jQuery.tmpl.js` - `unescape()` for API data processing
- `wwwroot/Scripts/flot-data.js` - `doPlot()`, `plot()`, `getRandomData()` for chart rendering

## Data Flow

1. OPC UA server exposes these type definitions
2. Dashboard clients consume type metadata
3. Controllers render values using `idealTextColor()` for readable text
4. Performance charts use flot-data.js for visualization