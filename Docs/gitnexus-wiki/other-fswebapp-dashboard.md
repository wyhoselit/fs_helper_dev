# Other — FsWebApp-Dashboard

# FsWebApp Dashboard Engine & Provider

## Purpose
Bridge external Web API data into FsDashboard system. Provides real-time status monitoring via HTTP/JSON polling, caching, and data transformation.

## Architecture
Module splits into two layers:
1. **Engine (`FsWeb.Status.Engine`)**: Logic for URL parsing, HTTP requests, and JSON-to-model mapping.
2. **Provider (`FsWeb.Status.Provider`)**: Integration layer implementing `IDataProvider` for the dashboard host.

```mermaid
graph LR
    Host[Dashboard Host] --> Provider[FsWebProvider]
    Provider --> Helper[WebAppHelper]
    Helper --> Cache[InMemoryCache]
    Helper --> API[Remote Web API]
```

## Key Components

### WebAppHelper
Central orchestrator for data retrieval.
*   **`GetData(string id)`**: Parses `StatusUrlFormat`, executes HTTP request, caches result, and extracts specific properties via `@@` syntax.
*   **Registry Integration**: `GetWebUrlFromRegistry()` reads base URL from `HKLM\SOFTWARE\FsWebApp`.

### FsWebProvider
Implements `IDataProvider`.
*   **Subscription**: Manages `FsDashboardItem` instances.
*   **Polling**: Uses `System.Timers.Timer` to trigger `UpdateData()` on items.
*   **Configuration**: Exposes `FsWebConfigurationForm` (WPF) for runtime settings (URL, Cache, Update Rate).

### FsDashboardItem
Represents a single monitored data point.
*   **`UpdateData()`**: Performs diff check on JSON values to minimize UI updates.
*   **`ForceUpdate`**: Bypasses diff check if enabled in provider settings.

## Data Flow
1.  **Browse**: `FsWebProvider.Browse()` calls `WebAppStatusHelper` to discover available endpoints.
2.  **Subscribe**: `Subscribe()` maps browse paths to `FsDashboardItem` instances.
3.  **Poll**: Timer triggers `FsDashboardItem.UpdateData()`.
4.  **Fetch**: `WebAppHelper` retrieves JSON, applies `@@` property extraction, and returns `StatusDataItem`.
5.  **Notify**: `FsWebProvider` fires `OnDataItemsChanged` if values differ from cache.

## Configuration
*   **Registry**: `ConfigFile` and `ConfigFolder` keys in `HKLM\SOFTWARE\FsWebApp` define the target API host.
*   **UI**: `FsWebConfigurationForm` allows per-provider overrides for `WebApiUrl`, `WebApiCacheSec`, and `UpdateRate`.

## Developer Notes
*   **Caching**: Uses `InMemoryCache` with configurable TTL.
*   **Threading**: `FsWebProvider` uses a dedicated worker thread for browsing and timers for polling to keep UI responsive.
*   **Dependencies**: Relies on `Foreshow.Helper` for core utilities and `Newtonsoft.Json` for serialization.