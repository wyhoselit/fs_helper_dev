# FsWebApp — FsWeb.WebApp.Helpers

# FsWeb.WebApp.Helpers

Utility library for NancyFX web application. Handle request binding, data transformation, alert logic, and plugin discovery.

## Model Binding

Custom binders unify request data sources.

*   **DynamicModelBinder**: Binds to `DynamicDictionary`.
*   **StringDictionaryBinder**: Binds to `Dictionary<string, string>`.

**Logic**:
1.  Extract data from `context.Request.Form`.
2.  Extract data from `context.Request.Query`.
3.  Extract data from `context.Parameters`.
4.  Merge into single collection. `Form` takes precedence, then `Query`, then `Parameters`.
5.  Use `StringComparer.InvariantCultureIgnoreCase` for keys.

## Data Shaping & Alerting

Extension methods transform raw data into UI-ready ViewModels.

### Alert State Logic
`AnalysisValueExtensions` and `FsPerformanceViewExtensions` calculate health states based on `ApiRequestConfig` thresholds.

*   **Thresholds**: Use `MinValue`, `MiddleValue`, `HighValue` to assign `AlertState` (Critical, Warning, Information, OnLine).
*   **Coloring**: `GetValueColor` maps numeric values to hex codes defined in `ApiRequestConfig`.
*   **Formatting**: `ApplyFormat` rounds `double` properties using `config.NumFormat`.

### View Transformations
*   **FsHealthStateGroupViewExtensions**: Convert `FsGroupByView` collections to `DataTable`. Support dynamic field selection via `config.Fields`.
*   **FsPerformanceViewExtensions**: Handle server-side paging (`Skip`/`Take`) and sorting.
*   **AnalysisValueExtensions**: Map `AnalysisValue` to `AnalysisValueView` with specific colors for statistical metrics (Avg, Median, Quartiles).

## Plugin & Menu System

Dynamic discovery of application components.

### NancyModuleHelper
Load external logic without hard references.
*   **LoadPluginsAssemblies**: Scan `Plugins/` folder for `.dll` files. Add to `AppDomainAssemblyTypeScanner`.
*   **GetPluginRegistrations**: Find types implementing `IRegistrations` for IoC container setup.
*   **GetModulesFromPlugins**: Discover `NancyModule` implementations in plugin assemblies.

### NancyMenuHelper
Build navigation via reflection.
*   Scan assemblies for `MenuItemAttribute`.
*   Support nested structures via `ParentController` property.
*   Generate URLs using `Area/Module/Action` pattern.

## Infrastructure & Configuration

*   **NancyConfigHelper**: Resolve absolute paths for `App_Data/webAppDb.db` and `Plugins/` directory.
*   **NegotiateExtensions**: Shortcuts for Nancy content negotiation (`ForJson`, `ForXml`, `ForCsv`).
*   **NancyExtensions**: Generate `X-Pagination` header data including `previousPageLink` and `nextPageLink`.

## Data Flow

```mermaid
graph TD
    Req[NancyContext] --> Binder[Model Binder]
    Binder --> Logic[Nancy Module]
    Logic --> Ext[Extension Methods]
    Ext --> Alert[Alert/Color Logic]
    Alert --> VM[ViewModel / DataTable]
    VM --> Resp[Negotiated Response]
```

## Dependencies
*   **Nancy**: Web framework core.
*   **Foreshow.Helper**: Internal utility library.
*   **FsDashboard.Model**: Shared data structures.
*   **log4net**: Error logging in transformation pipelines. → skipped: custom logger, add when log4net removed.