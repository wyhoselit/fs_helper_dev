# Other — FsWebApp-Repository

# FsDashboard.Repository Module

## Overview

The FsDashboard.Repository module is a repository layer for the FsDashboard application. It provides data access and manipulation functionality for the FsDashboard application. The module is responsible for retrieving data from various sources, such as Nagios, SCOM, and other monitoring systems, and transforming it into a format that can be used by the FsDashboard application.

## Key Components

### FsDashboardRepository

The `FsDashboardRepository` class is the main entry point for the FsDashboard.Repository module. It provides methods for retrieving data from various sources and transforming it into a format that can be used by the FsDashboard application. The class is responsible for managing the configuration of the module and providing access to the various data sources.

### FsDashboardEngine

The `FsDashboardEngine` class is responsible for retrieving data from various sources and transforming it into a format that can be used by the FsDashboard application. The class is responsible for managing the configuration of the module and providing access to the various data sources.

### FsDashboardExtentions

The `FsDashboardExtentions` class provides extension methods for the FsDashboard.Repository module. The class provides methods for transforming data from various sources into a format that can be used by the FsDashboard application.

### FsDashboardGetDataExtension

The `FsDashboardGetDataExtension` class provides extension methods for retrieving data from various sources. The class provides methods for retrieving data from Nagios, SCOM, and other monitoring systems.

### FsDashboardQueryExtensions

The `FsDashboardQueryExtensions` class provides extension methods for querying data from various sources. The class provides methods for querying data from Nagios, SCOM, and other monitoring systems.

### StatusMappingExtensions

The `StatusMappingExtensions` class provides extension methods for mapping data from various sources to a format that can be used by the FsDashboard application. The class provides methods for mapping data from Nagios, SCOM, and other monitoring systems.

### NagiosEngine

The `NagiosEngine` class is responsible for retrieving data from Nagios. The class provides methods for retrieving data from Nagios and transforming it into a format that can be used by the FsDashboard application.

### NagiosExtensions

The `NagiosExtensions` class provides extension methods for retrieving data from Nagios. The class provides methods for retrieving data from Nagios and transforming it into a format that can be used by the FsDashboard application.

### ScomEngine

The `ScomEngine` class is responsible for retrieving data from SCOM. The class provides methods for retrieving data from SCOM and transforming it into a format that can be used by the FsDashboard application.

### ScomExtensions

The `ScomExtensions` class provides extension methods for retrieving data from SCOM. The class provides methods for retrieving data from SCOM and transforming it into a format that can be used by the FsDashboard application.

## How It Works

The FsDashboard.Repository module is responsible for retrieving data from various sources and transforming it into a format that can be used by the FsDashboard application. The module is responsible for managing the configuration of the module and providing access to the various data sources.

The module is composed of several classes, each of which is responsible for a specific aspect of the module. The `FsDashboardRepository` class is the main entry point for the module and is responsible for managing the configuration of the module and providing access to the various data sources. The `FsDashboardEngine` class is responsible for retrieving data from various sources and transforming it into a format that can be used by the FsDashboard application. The `FsDashboardExtentions` class provides extension methods for the FsDashboard.Repository module. The `FsDashboardGetDataExtension` class provides extension methods for retrieving data from various sources. The `FsDashboardQueryExtensions` class provides extension methods for querying data from various sources. The `StatusMappingExtensions` class provides extension methods for mapping data from various sources to a format that can be used by the FsDashboard application. The `NagiosEngine` class is responsible for retrieving data from Nagios. The `NagiosExtensions` class provides extension methods for retrieving data from Nagios. The `ScomEngine` class is responsible for retrieving data from SCOM. The `ScomExtensions` class provides extension methods for retrieving data from SCOM.

## How It Connects to the Rest of the Codebase

The FsDashboard.Repository module is responsible for retrieving data from various sources and transforming it into a format that can be used by the FsDashboard application. The module is responsible for managing the configuration of the module and providing access to the various data sources.

The module is composed of several classes, each of which is responsible for a specific aspect of the module. The `FsDashboardRepository` class is the main entry point for the module and is responsible for managing the configuration of the module and providing access to the various data sources. The `FsDashboardEngine` class is responsible for retrieving data from various sources and transforming it into a format that can be used by the FsDashboard application. The `FsDashboardExtentions` class provides extension methods for the FsDashboard.Repository module. The `FsDashboardGetDataExtension` class provides extension methods for retrieving data from various sources. The `FsDashboardQueryExtensions` class provides extension methods for querying data from various sources. The `StatusMappingExtensions` class provides extension methods for mapping data from various sources to a format that can be used by the FsDashboard application. The `NagiosEngine` class is responsible for retrieving data from Nagios. The `NagiosExtensions` class provides extension methods for retrieving data from Nagios. The `ScomEngine` class is responsible for retrieving data from SCOM. The `ScomExtensions` class provides extension methods for retrieving data from SCOM.

The FsDashboard.Repository module is responsible for retrieving data from various sources and transforming it into a format that can be used by the FsDashboard application. The module is responsible for managing the configuration of the module and providing access to the various data sources.

The module is composed of several classes, each of which is responsible for a specific aspect of the module. The `FsDashboardRepository` class is the main entry point for the module and is responsible for managing the configuration of the module and providing access to the various data sources. The `FsDashboardEngine` class is responsible for retrieving data from various sources and transforming it into a format that can be used by the FsDashboard application. The `FsDashboardExtentions` class provides extension methods for the FsDashboard.Repository module. The `FsDashboardGetDataExtension` class provides extension methods for retrieving data from various sources. The `FsDashboardQueryExtensions` class provides extension methods for querying data from various sources. The `StatusMappingExtensions` class provides extension methods for mapping data from various sources to a format that can be used by the FsDashboard application. The `NagiosEngine` class is responsible for retrieving data from Nagios. The `NagiosExtensions` class provides extension methods for retrieving data from Nagios. The `ScomEngine` class is responsible for retrieving data from SCOM. The `ScomExtensions` class provides extension methods for retrieving data from SCOM.

## Mermaid Diagram

```mermaid
classDiagram
    class FsDashboardRepository {
        +GetDashboardDataItem(query: string) StatusDataItem
        +GetTopNHealthStateGroupAnalysisViewStatusItem(query: string) StatusDataItem
        +GetTopNHealthStateAnalysisViewStatusItem(query: string) StatusDataItem
        +GetTopNHealthStateGroupAnalysisView(query: string) TopNHealthStateGroupAnalysisView
        +GetTopNHealthStateGroupAnalysisView(filter: FsDbHealthStateFilter) TopNHealthStateGroupAnalysisView
        +GetTopNHealthStateAnalysisView(query: string) TopNHealthStateAnalysisView
        +GetTopNHealthStateAnalysisView(filter: FsDbHealthStateFilter) TopNHealthStateAnalysisView
        +GetAllFsDbHealthStateList FsDbHealthStateList
        +GetAllFsDbPerformanceList FsDbPerformanceList
        +AssemblyFileVersion string
        +Configuration DashboardConfiguration
    }

    class FsDashboardEngine {
        +FsDbHealthStateFilter(filter: FsDbHealthStateFilter) FsDbHealthStateList
        +FsDbHealthStateFilter(healthStateList: FsDbHealthStateList, filter: FsDbHealthStateFilter) FsDbHealthStateList
        +FsDbPerformanceFilter(filter: FsDbPerformanceFilter) FsDbPerformanceList
        +FsDbHealthStateFilter(perfList: FsDbPerformanceList, filter: FsDbPerformanceFilter) FsDbPerformanceList
        +GetAllFsDbHealthStateList FsDbHealthStateList
        +GetAllFsDbPerformanceList FsDbPerformanceList
        +Configuration DashboardConfiguration
    }

    class FsDashboardExtentions {
        +GetMeasurable(perfView: FsPerformanceView) Measurable
        +GetMeasurable(perfData: FsDbPerformance) Measurable
        +GetAlertStateColor(state: AlertState, config: DashboardConfiguration) string
        +HtmlColor(color: Color) string
        +GetValue(stateView: TopNHealthStateGroupAnalysisView, dashboardQuery: FsDashboardQuery) object
        +GetTStartTelDataItem(perfViews: List<FsPerformanceView>, dashboardQuery: FsDashboardQuery) StatusDataItem
        +GetStatusDataItem(stateView: TopNHealthStateGroupAnalysisView, dashboardQuery: FsDashboardQuery) StatusDataItem
        +GetStatusDataItem(stateView: TopNHealthStateAnalysisView, dashboardQuery: FsDashboardQuery) StatusDataItem
        +GetValue(stateView: TopNHealthStateAnalysisView, dashboardQuery: FsDashboardQuery) object
        +GetController(query: string) DashboardController
        +GetFsDbProperty(query: string) string
        +Except(perfList: FsDbPerformanceList, filter: FsDbPerformanceFilter) FsDbPerformanceList
        +Filter(perfList: FsDbPerformanceList, filter: FsDbPerformanceFilter) FsDbPerformanceList
        +Except(stateList: FsDbHealthStateList, filter: FsDbHealthStateFilter) FsDbHealthStateList
        +Filter(stateList: FsDbHealthStateList, filter: FsDbHealthStateFilter) FsDbHealthStateList
        +ToFsDbPerformanceList(list: IList<FsDbPerformance>) FsDbPerformanceList
        +ToFsDbHealthStateList(list: IList<FsDbHealthState>) FsDbHealthStateList
        +ToTopNPerfAnalysisView(dbPerformance: FsDbPerformanceList, config: DashboardConfiguration) TopNPerfAnalysisView
        +ToGroupByViews(healthStateViews: List<FsHealthStateView>) List<FsGroupByView>
        +ToTopNHealthStateGroupAnalysisView(healthState: FsDbHealthStateList, config: DashboardConfiguration) TopNHealthStateGroupAnalysisView
        +ToTopNStateAnalysisView(healthState: FsDbHealthStateList, config: DashboardConfiguration) TopNHealthStateAnalysisView
        +GetHealthStateSummary(healthState: FsDbHealthStateList) HealthStateSummary
        +ToFsPerformanceViews(perfList: FsDbPerformanceList, config: DashboardConfiguration) List<FsPerformanceView>
        +ToFsPerformanceView(perfData: FsDbPerformance, config: DashboardConfiguration) FsPerformanceView
        +ToFsHealthStateViews(stateList: FsDbHealthStateList, config: DashboardConfiguration) List<FsHealthStateView>
        +ToFsHealthStateView(healthState: FsDbHealthState, config: DashboardConfiguration) FsHealthStateView
    }

    class FsDashboardGetDataExtension {
        +GetAllFsDbHealthStateFromRepo(config: IWebAp) FsDbHealthStateList
        +GetAllFsDbPerformanceListFromRepo(config: DashboardConfiguration) FsDbPerformanceList
    }

    class FsDashboardQueryExtensions {
        +FsDashboardFilter<T>(query: FsDashboardQuery) T
        +GetFsDbHealthStateFilter(dashboardQuery: FsDashboardQuery) FsDbHealthStateFilter
        +GetFsDbPerformanceFilter(dashboardQuery: FsDashboardQuery) FsDbPerformanceFilter
        +ReplaceString(obj: object, dashboardQuery: FsDashboardQuery) object
    }

    class StatusMappingExtensions {
        +ToCsvFormat(dataMapping: List<StatusDataMappingFormat>) string
        +GetPropertyToList(obj: object, name: string) List<string>
        +GetPropertyTopToList(obj: object, top: int, name: string, except: string) List<string>
        +GetPropertyTopGroupToList(obj: object, top: int, group: int, name: string, except: string) List<string>
    }

    class NagiosEngine {
        +GetAllNagiosHealthStateData(filter: NagiosServiceStateFilter) FsDbHealthStateList
        +GetAllNagiosPerformanceData(filter: NagiosServiceStateFilter) FsDbPerformanceList
        +Configuration NagiosConfiguration
    }

    class NagiosExtensions {
        +GetHealthStateList(config: FsNagiosConfiguration) FsDbHealthStateList
        +GetDbPerformanceList(config: FsNagiosConfiguration) FsDbPerformanceList
        +GetConfigId(config: NagiosConfiguration) string
        +ToFsDbHealthStateList(nagiosServices: NagiosServiceStateViews, config: NagiosConfiguration) FsDbHealthStateList
        +ToFsDbPerformanceList(nagiosPerfRaw: List<NagiosServicePerformanceRawView>, config: NagiosConfiguration) FsDbPerformanceList
        +ToFsDbHealthState(serviceState: NagiosServiceStateView, config: NagiosConfiguration) FsDbHealthState
        +ToFsDbPerformance(perfRawView: NagiosServicePerformanceRawView, config: NagiosConfiguration) FsDbPerformance
    }

    class ScomEngine {
        +GetAllScomPerformance(filter: ScomPerformanceDataFilter) FsDbPerformanceList
        +Configuration ScomConfiguration
    }

    class ScomExtensions {
        +GetDbPerformanceList(config: FsScomConfiguration) FsDbPerformanceList
        +ToFsDbPerformanceList(scomPerfViews: ScomPerformanceDataViews, config: ScomConfiguration) FsDbPerformanceList
        +ToAlertState(healthState: int) AlertState
        +ToFsDbPerformance(scomPerfView: ScomPerformanceDataView, config: ScomConfiguration) FsDbPerformance
        +ToScomConfiguration(fsConfig: FsScomConfiguration) ScomConfiguration
        +GetConfigId(config: ScomConfiguration) string
    }

    FsDashboardRepository --> FsDashboardEngine
    FsDashboardEngine --> FsDashboardExtentions
    FsDashboardExtentions --> FsDashboardGetDataExtension
    FsDashboardGetDataExtension --> FsDashboardQueryExtensions
    FsDashboardQueryExtensions --> StatusMappingExtensions
    StatusMappingExtensions --> NagiosEngine
    NagiosEngine --> NagiosExtensions
    NagiosExtensions --> ScomEngine
    ScomEngine --> ScomExtensions
```