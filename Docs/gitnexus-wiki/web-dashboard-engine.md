# Web Dashboard Engine

# Web Dashboard Engine

## Purpose

Web Dashboard Engine provides data retrieval and caching layer for web-based dashboard visualization. Bridges external REST APIs to dashboard UI through structured data transformation.

## Architecture

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐
│   FsWebProvider │────│   WebAppHelper   │────│ External API    │
└─────────────────┘    └──────────────────┘    └─────────────────┘
                              │
                              ▼
                    ┌──────────────────┐
                    │     Cache        │
                    └──────────────────┘
```

## Key Components

### WebAppHelper.cs

Core data access class. Manages HTTP requests to external APIs, caching, and data transformation.

**Constructors:**
```csharp
new WebAppHelper(string baseUrl)
new WebAppHelper(string baseUrl, int cacheInSec)
new WebAppHelper(string baseUrl, int cacheInSec, ICache memCache)
```

**Key Properties:**
- `BaseUrl` - External API endpoint
- `CacheTime` - Cache duration in seconds
- `IsUseCachedData` - Toggle between fresh vs cached data
- `ForceUpdate` - Bypass cache on next request

**Key Methods:**
- `GetData(string id)` - Synchronous data retrieval with caching
- `GetServerData(string id)` - Raw server response
- `CanConnect` - Tests API connectivity

### WebAppHelper.Cache.cs (partial class)

Manages batch update operations for multiple URLs.

**Key Methods:**
- `CacheUrl(string cacheId)` - Queue URL for batch update
- `UpdateCache()` - Execute all queued updates
- `CacheUrlClean()` - Clear update queue

### WebAppHelper.Async.cs (partial class)

Async variants of data retrieval methods.

**Key Methods:**
- `GetDataAsync(string id, CancellationToken ct)` - Async data retrieval
- `GetServerDataAsync(string id, CancellationToken ct)` - Async raw response

### WebAppExtensions.cs

Extension methods for `StatusUrlFormat` parsing.

**Key Methods:**
- `GetUrl()` - Extracts base URL
- `GetQuery()` - Extracts query string
- `GetProperty()` - Extracts property name
- `GetFields()` - Parses field parameters
- `GetRequestId()` - Generates unique cache key

### WebAppStatusHelper.cs

Builds dashboard folder structure for browsing.

**Key Methods:**
- `BrowseFolder()` - Creates root folder with Performance/HealthState children
- `TopNPerfAnalysisView()` - Performance analysis view structure
- `TopNHealthStateAnalysisView()` - Health state analysis view structure

### DataItemDescriptions/

**FolderItemDescription.cs**
- Tree node for dashboard folders
- Async worker thread populates children

**PropertyDescription.cs**
- Leaf node for individual data properties
- Maps display name, description, and data type

### WebAppConfig.cs

Configuration model for host/port settings.

## Data Flow

1. **Browse**: `FsWebProvider.Browse()` → `WebAppStatusHelper.BrowseFolder()` → builds folder tree
2. **Update**: `CacheUrl()` → `UpdateCache()` → parallel HTTP requests → cache population
3. **Read**: `GetData()` → checks cache → transforms JSON → returns `OperationStatus`

## Integration Points

- **Consumers**: FsWebProvider, FsDashboardItem
- **Dependencies**: StatusUrlFormat, ICache, OperationStatus
- **External**: REST APIs via HttpClient pattern
- **Registry**: `GetWebUrlFromRegistry()` reads HKLM\SOFTWARE\FsWebApp

## Cache Strategy

Dual cache system:
- `_fsWebUpdateList` - Pending update queue (ConcurrentDictionary)
- `_fsWebRunningList` - In-flight request tracking
- `ICache` - Runtime data storage (default: InMemoryCache)