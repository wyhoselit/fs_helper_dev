# Other — Release.Packages-FsWebApp.Elk

# Release.Packages-FsWebApp.Elk — TopView Type Definition

## Purpose

Defines OPC UA address space types for a **TopView** dashboard component displaying ranked/top-N analysis data with alert states, values, and visibility controls. Used in FactoryStudio/Elk web dashboard for real-time monitoring.

## Type Hierarchy

```
TopView (root)
├── TopNAnalysisView (subtype)
│   └── TopNAnalysisGroupView (subtype)
```

## TopView — Data Items

| BrowseName | DataType | Description |
|------------|----------|-------------|
| `Title` | String (12) | View title |
| `Top0_AlertState` ... `Top19_AlertState` | String (12) | Alert color/state (default "Gray") |
| `Top0_DisplayName` ... `Top19_DisplayName` | String (12) | Display label |
| `Top0_ModificationTime` ... `Top19_ModificationTime` | DateTime (13) | Last update timestamp |
| `Top0_Value` ... `Top19_Value` | String (12) | Numeric value (default "0") |
| `Top0_Visibility` ... `Top19_Visibility` | String (12) | Visibility state (0=visible, "Collapsed" for 10+) |
| `Top0_Description` ... `Top4_Description` | String (12) | Description (only Top0-Top4) |
| `Top0_Url` ... `Top4_Url` | Custom (70082) | Navigation URL (only Top0-Top4) |
| `TopNArray` | String (12), ValueRank=-2 | Array of top-N identifiers |

**Pattern**: 20 ranked slots (Top0–Top19). First 5 (Top0–Top4) include Description + Url. Slots 10–19 default Visibility="Collapsed".

## TopNAnalysisView — Data Items

### Alert Summary
| BrowseName | DataType | Purpose |
|------------|----------|---------|
| `AlertState` | String | Overall state (default "LimeGreen") |
| `AlertSummary_CriticalCount` / `Percent` | String | Critical alert counts |
| `AlertSummary_WarningCount` / `Percent` | String | Warning alert counts |
| `AlertSummary_InformationCount` / `Percent` | String | Info alert counts |
| `AlertSummary_OffLineCount` / `Percent` | String | Offline counts |
| `AlertSummary_OnLineCount` / `Percent` | String | Online counts |
| `AlertSummary_UnKnownCount` / `Percent` | String | Unknown counts |
| `AlertSummary_TotalCount` | String | Total monitored items |

### Statistical Analysis
| BrowseName | DataType | Purpose |
|------------|----------|---------|
| `AnalysisValue_Min` / `Max` / `Avg` | String | Basic stats |
| `AnalysisValue_Median` | String | Median |
| `AnalysisValue_FirstQuartile` / `ThirdQuartile` | String | Quartiles |
| `AnalysisValue_InterQuartileRange` | String | IQR |

### Metadata
| BrowseName | DataType | Purpose |
|------------|----------|---------|
| `LastUpdateTime` | DateTime | Last refresh |
| `MaintenanceCount` | String | Items in maintenance |
| `TotalCount` | String | Total items in group |

## TopNAnalysisGroupView — Data Items

Per-rank slots (Top0_1 through Top12_1) with:
- `AlertState` (some default "LimeGreen")
- `DisplayName`
- `ModificationTime` (DateTime)
- `Value` (default "0")
- `Visibility` (default "0")

Only 13 slots (0–12) vs 20 in parent.

## Client-Side Controllers (Call Graph)

```
fsdbPerformanceController.js          fsdbHealthStateController.js
├── DirectValue()                     ├── DirectValue()
├── renderedValue()                   ├── renderTextBox()
├── renderedHealth()                  ├── renderedHealth()
├── renderedAlert()                   ├── renderedAlert()
└── idealTextColor() ← getRGBComponents()   └── idealTextColor() ← getRGBComponents()

flot-data.js (charting)
├── getRandomData()
├── doPlot()
└── plot()
```

**Shared logic**: `idealTextColor()` computes contrast color for alert backgrounds. Used by both controllers for `DirectValue`, `renderedValue`, `renderedHealth`, `renderedAlert`.

**Health controller extra**: `renderTextBox()` → `formatXml()` for XML formatting.

**Data flow**: Controllers call `ApiData()` → `unescape()` (jQuery.tmpl) for server data retrieval.

## Integration Points

- **OPC UA Server**: Types exported via XML for address space registration
- **Web Dashboard**: JavaScript controllers bind to these type instances
- **Real-time Updates**: `ModificationTime` / `LastUpdateTime` drive UI refresh
- **Alert Propagation**: `AlertState` + `AlertSummary_*` drive status indicators
- **Navigation**: `Url` fields (Top0–Top4) enable drill-down

## Usage Notes

- **TopView**: General-purpose top-N list (20 items)
- **TopNAnalysisView**: Aggregated analysis with statistics
- **TopNAnalysisGroupView**: Grouped top-N (13 items) for subgroup display
- All `ValueRank=-1` (scalar) except `TopNArray` (`ValueRank=-2` = array)
- No historizing (`IsHistorizing=false`) — real-time only
- All items writable (`IsReadOnly=false`) — server pushes updates

## File Location

`Release.Packages/FsWebApp.Elk/App_Data/Types/TopView.xml`