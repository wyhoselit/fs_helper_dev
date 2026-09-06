# Other — FsWebApp-FsWeb.WebApp.Helpers

# FsWebApp.FsWeb.WebApp.Helpers Module Documentation

## Overview

Module provides helper utilities for FsWeb application, covering model binding, Nancy framework extensions, menu generation, plugin loading, and data transformation for dashboard views.

## Core Components

### Model Binders

#### DynamicModelBinder
Binds request data to `DynamicDictionary` objects. Merges form, query, and route parameters.

```csharp
public class DynamicModelBinder : IModelBinder
{
    public object Bind(NancyContext context, Type modelType, object instance, 
        BindingConfig configuration, params string[] blackList);
    public bool CanBind(Type modelType);
}
```

**Key methods:**
- `GetDataFields()` - Merges form/query/parameters into dictionary
- `ConvertDynamicDictionary()` - Converts Nancy's DynamicDictionary to IDictionary
- `Merge()` - Combines multiple dictionaries with case-insensitive keys

#### StringDictionaryBinder
Binds request data to `Dictionary<string, string>`. Similar structure to DynamicModelBinder but for strongly-typed dictionaries.

### Extension Classes

#### AnalysisValueExtensions
Transforms `AnalysisValue` statistics into view models with color coding.

```csharp
public static class AnalysisValueExtensions
{
    public static AnalysisValueView ToAnalysisValueView(this AnalysisValue value, ApiRequestConfig config);
    public static AnalysisValue ApplyFormat(this AnalysisValue value, ApiRequestConfig config);
    public static TopNPerfAnalysisView ApplyAlertState(this TopNPerfAnalysisView view, ApiRequestConfig config);
    public static List<FsPerformanceView> ApplyAlertState(this List<FsPerformanceView> list, ApiRequestConfig config);
    public static string GetValueColor(this double value, ApiRequestConfig config);
}
```

#### ApiRequestExtensions
Configures color ranges and schema for API requests.

```csharp
public static class ApiRequestExtensions
{
    public static ApiRequestConfig ApplyColorSchema(this ApiRequestConfig config, IWebAppRepository repo);
    public static ApiRequestConfig ApplyColorRange(this ApiRequestConfig config, AnalysisValue analysisValue);
    public static ApiRequestConfig AddColorRange(this ApiRequestConfig config, ColorRange range);
    public static bool IsExists(this List<ColorRange> ranges, ColorRange range);
}
```

#### FsHealthStateGroupViewExtensions
Transforms health state group data into tabular format.

```csharp
public static class FsHealthStateGroupViewExtensions
{
    public static TopNHealthStateGroupAnalysisView ApplyAnalysisView(this TopNHealthStateGroupAnalysisView view, ApiRequestConfig config);
    public static DataTable ToDataTable(this IEnumerable<FsGroupByView> views, ApiRequestConfig config);
    public static List<FsGroupByView> ApplyReplace(this IEnumerable<FsGroupByView> views, ApiRequestConfig config);
    public static List<FsGroupByView> ApplyRowNumber(this IEnumerable<FsGroupByView> views);
}
```

#### FsHealthStateViewExtensions
Processes individual health state views.

```csharp
public static class FsHealthStateViewExtensions
{
    public static void ApplyStateSummaryColor(this HealthStateSummary summary, ApiRequestConfig config);
    public static TopNHealthStateAnalysisView ApplyAnalysisView(this TopNHealthStateAnalysisView view, ApiRequestConfig config);
    public static List<FsHealthStateView> ApplyReplace(this IEnumerable<FsHealthStateView> views, ApiRequestConfig config);
    public static List<FsHealthStateView> ApplyRowNumber(this IEnumerable<FsHealthStateView> views);
}
```

#### FsPerformanceViewExtensions
Handles performance view transformations and formatting.

```csharp
public static class FsPerformanceViewExtensions
{
    public static void ApplyFormatAnalysisView(this TopNPerfAnalysisView view, ApiRequestConfig config);
    public static HealthStateSummary GetAlertStateSummary(this IEnumerable<double?> alertStates, ApiRequestConfig config);
    public static TopNPerfAnalysisView ApplyAnalysisColor(this TopNPerfAnalysisView view, ApiRequestConfig config);
    public static List<FsPerformanceView> ApplyRowNumber(this IEnumerable<FsPerformanceView> views);
    public static List<FsPerformanceView> ApplyReplace(this IEnumerable<FsPerformanceView> views, ApiRequestConfig config);
    public static List<FsPerformanceView> ApplyColor(this IEnumerable<FsPerformanceView> views, ApiRequestConfig config);
}
```

#### NancyExtensions
Extends Nancy framework functionality.

```csharp
public static class NancyExtensions
{
    public static Dictionary<string, string> ToDictionary(this DynamicDictionary dictionary);
    public static Dictionary<string, string> ReplaceDictionary(this string[] replace, string splitBy);
    public static string GetPaginationHeader(this Dictionary<string, string> query, Url requestUrl, 
        ApiRequestConfig config, int totalCount);
}
```

#### NegotiateExtensions
Content negotiation helpers for Nancy responses.

```csharp
public static class NegotiateExtensions
{
    public static Negotiator ForJson(this Negotiator negotiator, object model);
    public static Negotiator ForXml(this Negotiator negotiator, object model);
    public static Negotiator ForCsv(this Negotiator negotiator, object model);
    public static Negotiator OrPartial(this Negotiator negotiator, object model);
}
```

### Menu Generation

#### NancyMenuHelper
Auto-generates navigation menus from Nancy modules using `MenuItemAttribute`.

```csharp
public static class NancyMenuHelper
{
    public static List<Menu> CreateMenu();
    private static Menu CreateAreaMenuItemFromModule(Type module, MenuItemAttribute attribute);
    private static Menu CreateAreaMenuItemFromAction(Type module, MethodInfo method, MenuItemAttribute attribute);
    private static string CreateActionPath(string area, string module, string action);
    private static string GetAreaNameForModule(Type module);
}
```

### Plugin System

#### NancyModuleHelper
Manages plugin assembly loading and registration.

```csharp
public static class NancyModuleHelper
{
    public static IEnumerable<TypeRegistration> GetPluginRegistrations();
    public static List<Assembly> LoadPluginsAssemblies();
    public static IEnumerable<ModuleRegistration> GetModulesFromPlugins();
}
```

### Configuration

#### NancyConfigHelper
Provides path configuration for Nancy application.

```csharp
public static class NancyConfigHelper
{
    public static string GetWebAppDbPath { get; }
    public static string GetPluginsPath { get; }
    public static string GetRootPath();
}
```

## Architecture Flow

```mermaid
graph TD
    A[Request] --> B[Model Binders]
    B --> C[DynamicModelBinder/StringDictionaryBinder]
    C --> D[GetDataFields]
    D --> E[Merge Form/Query/Route]
    
    F[Dashboard Views] --> G[Extensions]
    G --> H[AnalysisValueExtensions]
    G --> I[FsPerformanceViewExtensions]
    G --> J[FsHealthStateViewExtensions]
    G --> K[FsHealthStateGroupViewExtensions]
    
    L[Nancy Pipeline] --> M[NancyExtensions]
    L --> N[NegotiateExtensions]
    
    O[Application Startup] --> P[NancyModuleHelper]
    P --> Q[Load Plugins]
    P --> R[Register Types]
    
    S[Menu System] --> T[NancyMenuHelper]
    T --> U[Scan Modules]
    T --> V[Generate Menu Items]
```

## Integration Points

### Dependencies
- **Nancy** - Web framework
- **Foreshow.Helper** - Utility functions (FileHelper, String extensions)
- **log4net** - Logging
- **FSDashboard.Model** - Domain models (AnalysisValue, ColorRange, etc.)
- **FsWeb.Models** - View models (Menu, SubMenu)
- **FsWeb.Repository** - Data access

### Usage in Bootstrapper
```csharp
// Core Bootstrapper
ApplicationStartup(GetModulesFromPlugins, ConfigureApplicationContainer);

// Plugin registration
ConfigureApplicationContainer(container => 
    container.Register(GetPluginRegistrations()));
```

### Model Binding Registration
Binders registered in Nancy configuration to handle `DynamicDictionary` and `Dictionary<string, string>` types.

## Key Patterns

1. **Extension Method Pattern** - All transformation logic in extension classes
2. **Chain of Responsibility** - Extension methods chain together (e.g., `ApplyReplace().ApplySort().ApplyRowNumber()`)
3. **Plugin Architecture** - Dynamic assembly loading from Plugins directory
4. **Attribute-Based Menu** - `[MenuItem]` attribute drives navigation generation

## Color Configuration Flow

1. `ApiRequestConfig.ApplyColorSchema()` - Loads default colors from DB config
2. `ApiRequestConfig.ApplyColorRange()` - Sets up value ranges based on data statistics
3. `AnalysisValueExtensions.GetValueColor()` - Maps values to colors based on ranges
4. `ApplyAlertState()` - Assigns alert states (Critical/Warning/Information) based on thresholds