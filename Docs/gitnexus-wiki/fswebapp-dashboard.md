# FsWebApp — Dashboard

# FsWebApp — Dashboard Module Documentation

## Purpose
Provides a reusable engine for querying Foreshow WebApi services, caching results, and populating UI tree views (performance, health‑state). The module centralises URL construction, request/response handling, and cache invalidation for dashboard widgets.

## Core Classes & Interfaces

| Name | Namespace | Key Responsibility |
|------|-----------|--------------------|
| **WebAppHelper** | `FsWeb.Status.Engine` | Holds base URL, cache time, `ConcurrentDictionary` caches, methods `GetData`, `GetServerData`, `UpdateCache`, `CacheUrl`. |
| **WebAppStatusHelper** | `FsWeb.Status.Engine` | Builds `FolderItemDescription` trees (performance, health‑state) with `PropertyDescription` entries. |
| **FolderItemDescription** | `FsWeb.Status.Engine.DataItemDescriptions` | Base class for tree nodes; supports asynchronous `Browse` via a worker thread. |
| **PropertyDescription** | `FsWeb.Status.Engine.DataItemDescriptions` | Generates property metadata (display name, description, browse path, data type). |
| **StatusUrlFormat** (model) | `FsDashboard.Model.ViewModel` | Encapsulates a full URL, query string, property selector, and methods `GetUrl`, `GetQuery`, `GetProperty`, `GetRequestId`, `GetFields`, `IsComplete`. |
| **FsDashboardItem** | `FsWeb.Status.Provider.DataItems` | Provider‑side data item that wraps `WebAppHelper` and implements `UpdateData` / `UpdateDataAsync`. |
| **FsWebProvider** | `FsWeb.Status.Provider` | Data‑provider implementation that creates a `WebAppHelper` instance, subscribes items, and drives periodic updates. |

## Cache Management

- **`_fsWebUpdateList`** (`ConcurrentDictionary<string, StatusUrlFormat>`) stores URLs awaiting update.
- **`_fsWebRunningList`** (`ConcurrentDictionary<string, bool>`) tracks in‑flight updates to avoid duplicate requests.
- **`CacheUrl(string cacheId)`** – inserts a URL format into `_fsWebUpdateList` if not already present (key = `GetRequestId`).
- **`CacheUrlClean()`** – clears `_fsWebUpdateList`.
- **`UpdateCache()`** – iterates `_fsWebUpdateList`, launches an async task per entry, calls `GetAsyncOperationStatus` (timeout 400 s), stores result via `_cacheData.GetOrUpdateRuntimeData`, then removes the key from `_fsWebRunningList` in `finally`.
- Cache time is configured via `WebApiCacheSec` (default 19 s) and stored as `TimeSpan _cacheTime`.
- Underlying cache is an `InMemoryCache` from `Foreshow.Helper`.

## Status URL Format Operations (`WebAppExtensions.cs`)

| Method | Description |
|--------|-------------|
| `GetUrl(statusUrl)` | Returns URL up to `?` or `PropertySplitWith` delimiter. |
| `GetQuery(statusUrl)` | Extracts query string after `?`, trims at `PropertySplitWith`. |
| `GetProperty(statusUrl)` | Splits URL at `PropertySplitWith`, returns second part (property names). |
| `GetRequestId(statusUrl)` | Concatenates URL and query (used as dictionary key). |
| `GetFields(statusUrl)` | Parses `fields=` query parameter, returns array of field names. |
| `IsComplete(statusUrl)` | Validates that URL contains required components. |

## Data Retrieval Flow

1. **Provider initiates update** – `FsDashboardItem.UpdateData()` calls `_webAppHelper.GetData(Id)`.
2. **Helper resolves URL** – constructs `StatusUrlFormat` from the ID string.
3. **Cache check** – if `IsUseCachedData` is true, attempts `_cacheData.GetRuntimeData<OperationStatus>`; otherwise calls `_cacheData.GetOrUpdateRuntimeData` with a lambda that invokes `statusUrl.GetUrl().GetAsyncOperationStatus(query)`.
4. **Async operation** – `GetAsyncOperationStatus` performs an HTTP GET to the WebApi endpoint, returns `OperationStatus` (status flag + data JSON).
5. **Result processing** – parsed `StatusDataItem` is extracted; property values (e.g., `AnalysisValue`, `healthStateSummary`) are resolved via `ParseObjectProperties` and optional field filtering.
6. **Cache store** – result is stored under the request ID; subsequent calls within `_cacheTime` return the cached value.
7. **Cache invalidation** – `UpdateCache` can be called manually or on a timer to refresh all pending URLs.

## Browsing & Tree Population

- **`WebAppStatusHelper.BrowseFolder()`** creates a root folder “Foreshow WebApi” with child folders “Performance” and “Health State”.
- **`TopNPerfAnalysisView()`** and **`TopNHealthStateAnalysisView()`** populate property descriptors for each measurable (e.g., `AnalysisValue`, `healthStateSummary`, `ApiRequestConfig`). Property paths include a query string (`/sdata/performance/topNAnalysisView.json?`) and a `@@` selector for nested values.
- **`FolderItemDescription.Browse()`** starts a worker thread that, after completion, adds child descriptions to `_children`. UI tree uses these descriptions to render expandable nodes.

## Configuration

- **`WebAppConfig`** holds `Host` and `Port`; loaded from registry or app settings via `WebAppHelper.GetWebUrlFromRegistry()`.
- **`FsWebConfiguration`** / **`FsWebConfigurationForm`** provide a UI (XAML) to set provider name, update rate, cache seconds, and WebApi URL.
- `UpdateRate` (seconds) and `WebApiCacheSec` control how often `FsDashboardItem.UpdateData` runs and how long results stay cached.

## Testing

- **`WebAppHelperTests`** – unit tests for connection, `GetData` with various URL patterns, async retrieval, and cache behaviour.
- **`WebAppExtensionsTests`** – validates `StatusUrlFormat` parsing (empty ID, path‑only, query‑only, property selector, fields).
- **`WebAppStatusHelperTests`** – exercises folder/property tree generation.

## Mermaid Diagram (call graph)

```mermaid
graph TD
    FsWebProvider[FsWebProvider] -->|creates| WebAppHelper[WebAppHelper]
    WebAppHelper -->|"GetData(id)"| Cache[InMemoryCache]
    Cache -->|lookup/store| StatusUrl[StatusUrlFormat]
    StatusUrl -->|GetAsyncOperationStatus| WebApi[WebApi Service]
    WebApi -->|JSON response| WebAppHelper
    WebAppHelper -->|OperationStatus| FsDashboardItem[FsDashboardItem]
    FsDashboardItem -->|UpdateData| DashboardUI[Dashboard UI]
    UpdateCache[UpdateCache] -->|iterates| _fsWebUpdateList[ConcurrentDictionary]
    CacheUrl[CacheUrl] -->|adds| _fsWebUpdateList
```

*Diagram shows the primary data path: provider → helper → cache → URL format → WebApi → result back to provider → UI. Cache and URL‑format components are highlighted.*

## Integration Points

- **FsDashboard.Model** supplies `StatusDataItem`, `StatusUrlFormat`, and model‑level helpers (`FromJson`, `ParseObjectProperties`).
- **Foreshow.Helper** provides `InMemoryCache`, `OperationStatus`, and logging (`log4net`).
- **Status.DataConnector** interfaces (`IDataProvider`, `IDataProviderConfiguration`) enable the module to be registered as a Foreshow data provider.
- **Registry** (`FsWebHelper.RegistryRead`) can supply default WebApi URL and cache seconds at startup.

## Typical Usage Sequence

1. **Provider initialization** – `FsWebProvider` reads config, creates `WebAppHelper(_webApiUrl, cacheSec, cache)`.
2. **Item registration** – each dashboard item is instantiated with a reference to the helper and an ID (e.g., `"/sdata/performance/topNPerfAnalysisView/PerformanceView_0.DisplayName?unit=%&page=2&pagesize=1"`).
3. **Periodic update** – provider’s timer calls `FsDashboardItem.UpdateData()` (or `UpdateDataAsync()`), which fetches data, compares with previous value, and updates the UI if changed.
4. **Cache refresh** – `UpdateCache()` may be invoked manually or on a schedule to purge stale entries from `_fsWebUpdateList`.
5. **Configuration changes** – adjusting `WebApiCacheSec` or `UpdateRate` via the configuration form takes effect on the next timer tick.

## Points for Contributors

- **Do not modify `_fsWebUpdateList` or `_fsWebRunningList` outside `CacheUrl`, `CacheUrlClean`, and `UpdateCache`** – these dictionaries control concurrency and duplicate‑request prevention.
- **When adding new property descriptors**, follow the pattern in `TopNPerfAnalysisView` / `TopNHealthStateAnalysisView`: create a `PropertyDescription` with display name, description, browse path, and property selector (or `fields` query).
- **Cache time** is expressed in seconds via `WebApiCacheSec`; changing it requires a restart or a manual `CacheUrlClean` + `UpdateCache` cycle.
- **Thread safety** – all dictionary operations use `ConcurrentDictionary` methods (`TryAdd`, `TryGetValue`, `GetOrUpdate`, `AddOrUpdate`). No external locks are required.
- **Error handling** – `GetData` returns `OperationStatus` with `Status = false` and a descriptive message on failure; callers should inspect `Status` before accessing `Data`.