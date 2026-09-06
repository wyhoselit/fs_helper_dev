# Configuration

# TopView Configuration Module

## Overview

The TopView module defines an OPC UA type system for managing dashboard-style "Top N" visualization components. It provides a structured data model for displaying ranked items with alert states, visibility controls, and statistical analysis capabilities.

## Architecture

```mermaid
graph TD
    A[TopView] --> B[TopNAnalysisView]
    B --> C[TopNAnalysisGroupView]
    A --> D[TopN Items 0-19]
    B --> E[Alert Summary Metrics]
    B --> F[Analysis Value Statistics]
    C --> G[Grouped TopN Items]
```

## Type Hierarchy

### TopView (Base Type)
Root type containing display configuration for up to 20 ranked items (Top0 through Top19). Each slot supports:

| Property | DataType | Description |
|----------|----------|-------------|
| `Title` | String | View title |
| `TopNArray` | String[] | Array data for TopN items |
| `Top#_DisplayName` | String | Display label for item # |
| `Top#_Description` | String | Optional description (items 0-4) |
| `Top#_Url` | Url | Navigation target (items 0-4) |
| `Top#_Value` | String | Item value |
| `Top#_AlertState` | String | Alert indicator (default: "Gray") |
| `Top#_Visibility` | String | Visibility state (0=hidden, 1=visible) |
| `Top#_ModificationTime` | DateTime | Last modified timestamp |

### TopNAnalysisView
Extends TopView with aggregated metrics for dashboard analytics:

**Alert Summary**
- `AlertSummary_CriticalCount` / `CriticalPercent`
- `AlertSummary_WarningCount` / `WarningPercent`
- `AlertSummary_InformationCount` / `InformationPercent`
- `AlertSummary_OnLineCount` / `OnLinePercent`
- `AlertSummary_OffLineCount` / `OffLinePercent`
- `AlertSummary_UnKnownCount` / `UnKnownPercent`
- `AlertSummary_TotalCount`

**Statistical Analysis Values**
- `AnalysisValue_Min`, `AnalysisValue_Max`
- `AnalysisValue_Avg`, `AnalysisValue_Median`
- `AnalysisValue_FirstQuartile`, `AnalysisValue_ThirdQuartile`
- `AnalysisValue_InterQuartileRange`

**Additional Properties**
- `AlertState` — Overall view state (e.g., "LimeGreen")
- `MaintenanceCount`, `TotalCount`
- `LastUpdateTime` — DateTime of last refresh

### TopNAnalysisGroupView
Extends TopNAnalysisView with grouped item tracking. Adds secondary TopN slots (Top0_1 through Top12_1) for nested groupings.

## NodeId Pattern

All data items use the namespace index 3 with string identifiers:

```
Format: {GUID};3;s
Example: 8640E2ABE084444CBC0C3849DA3DEBF0;3;s
```

## Data Constraints

- All items are `DataItem` type (OPC UA base type)
- `ValueRank: -1` indicates scalar values
- `ValueRank: -2` on `TopNArray` indicates array/matrix
- No historizing, no guaranteed delivery
- All properties are read/write (`IsReadOnly: false`)

## Alert State Values

The `AlertState` fields use color indicators:
- `Gray` — Default/neutral state
- `LimeGreen` — Normal/healthy state

Visibility descriptions include:
- `Collapsed` — Item is hidden by default
- `0` — Numeric visibility flag