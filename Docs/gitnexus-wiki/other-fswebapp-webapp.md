# Other — FsWebApp-WebApp

# FsWebApp-WebApp Module Documentation

## Overview

FsWebApp-WebApp implements an OPC UA information model for dashboard visualization. The module defines node types representing hierarchical view structures with configurable display properties, alert states, and analysis data.

## Architecture

### Node Type Hierarchy

```
TopView (Base View)
├── Top0 - Top19 (Individual Top Views)
│   ├── AlertState (Gray default)
│   ├── DisplayName
│   ├── Description
│   ├── Url
│   ├── Value
│   ├── Visibility (0=Collapsed, 1=Expanded)
│   ├── ModificationTime
│   └── _1 suffix variants (TopNAnalysisGroupView)
└── TopNArray (Array container)

TopNAnalysisView (Analysis View)
├── AlertSummary_* (Count/Percent metrics)
├── AnalysisValue_* (Statistical measures)
├── MaintenanceCount
├── TotalCount
└── LastUpdateTime

TopNAnalysisGroupView (Grouped Analysis)
└── Top*_1 variants (AlertState, DisplayName, Value, Visibility, ModificationTime)
```

## Key Components

### TopView Node Type

Primary dashboard view container with 20 top-level view slots (Top0-Top19).

**Core Data Items:**
- `Title` - View title (default: "Title")
- `Top*_AlertState` - Visual state indicator (default: Gray)
- `Top*_DisplayName` - User-facing name
- `Top*_Description` - Detailed description
- `Top*_Url` - Navigation target
- `Top*_Value` - Current value (default: 0)
- `Top*_Visibility` - Expansion state (0=Collapsed, 1=Expanded)
- `Top*_ModificationTime` - Last update timestamp

### TopNAnalysisView Node Type

Statistical analysis container for aggregated metrics.

**Alert Summary Metrics:**
- `AlertSummary_CriticalCount/Percent`
- `AlertSummary_WarningCount/Percent`
- `AlertSummary_OnLineCount/Percent`
- `AlertSummary_OffLineCount/Percent`
- `AlertSummary_UnKnownCount/Percent`
- `AlertSummary_TotalCount`

**Analysis Values:**
- `AnalysisValue_Avg`, `Min`, `Max`, `Median`
- `AnalysisValue_FirstQuartile`, `ThirdQuartile`
- `AnalysisValue_InterQuartileRange`

### TopNAnalysisGroupView Node Type

Nested view groups within analysis context. Each Top*_1 item contains:
- `AlertState` - Status indicator
- `DisplayName` - Group name
- `Value` - Current metric
- `Visibility` - Expansion state
- `ModificationTime` - Update timestamp

## Integration Points

### Web Service Layer

Located in `FsWeb.WebApp.Elk/Core/`:
- `NancySelfHostService.cs` - Self-hosted Nancy web server
- `CsvProcessor.cs` → `CsvResponse.cs` - CSV data export
- `CsvSerializer.cs` - Serialization logic

### Configuration Management

Located in `FsWeb.WebApp.Elk/WinSetting/`:
- `WebAppConfigSetting.cs` - Registry-based configuration
- `ResetRegistryInstall()` - Configuration reset
- `SwichServiceInstall()` - Service installation toggle

### Data Flow

```
Registry Config → WebAppConfig → Nancy Routes → Client
     ↑              ↓
RegistryHelper   Bootstrapper → Module Registration
```

### HTTP Endpoints

API modules expose:
- `ApiConfigurationModule.cs` - Configuration CRUD
- `ApiElkConfigModule.cs` - ELK stack configuration

## Usage Patterns

### View State Management

```xml
<Top0_Visibility>0</Top0_Visibility>  <!-- Collapsed -->
<Top0_Visibility>1</Top0_Visibility>  <!-- Expanded -->
```

### Alert State Values

- `Gray` - Default/inactive
- `LimeGreen` - Active/healthy
- `Red` - Critical
- `Yellow` - Warning

### Statistical Analysis

Analysis values populated from data processing pipeline:
- `AnalysisValue_Avg` - Mean calculation
- `AnalysisValue_InterQuartileRange` - IQR = Q3 - Q1

## Dependencies

**Internal:**
- Nancy framework for HTTP routing
- CsvHelper for data serialization
- Foreshow.Helper for registry operations

**External:**
- OPC UA .NET Standard library
- Topshelf for Windows service hosting
- Entity Framework for data persistence

## File Locations

```
FsWebApp/WebApp/FsWeb.WebApp.Elk/App_Data/Types/TopView.xml  (this file)
FsWeb.WebApp.Elk/Core/                                       (service layer)
FsWeb.WebApp.Elk/WinSetting/                                (configuration)
FsWeb.WebApp/Modules/                                       (API endpoints)
```