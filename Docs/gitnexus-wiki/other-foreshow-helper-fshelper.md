# Other — Foreshow.Helper-FSHelper

# FSHelper.Repo.SqLite Module Documentation

## Purpose

SQLite-based caching repository providing persistent, thread-safe cache storage with expiration support. Implements repository pattern over Entity Framework 6 with SQLite backend.

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────┐
│                    FSHelper.Repo.SqLite                      │
├─────────────────────────────────────────────────────────────┤
│  ┌──────────────────┐    ┌──────────────────────┐          │
│  │ SqLiteCacheRepo  │───▶│ SqLiteCacheDbContext │          │
│  │ (Main API)       │    │ (EF DbContext)       │          │
│  └────────┬─────────┘    └──────────┬───────────┘          │
│           │                         │                       │
│  ┌────────▼────────┐    ┌──────────▼───────────┐          │
│  │ ISqLiteCacheRepo│    │ CacheHistory (Model) │          │
│  │ (Interface)     │    │                      │          │
│  └─────────────────┘    └──────────────────────┘          │
│           │                                                │
│  ┌────────▼────────┐    ┌──────────────────────┐          │
│  │ SqLiteConfig    │    │ FsHelperExtensions   │          │
│  │ (Config)        │    │ (ToCacheHistory,etc) │          │
│  └─────────────────┘    └──────────────────────┘          │
└─────────────────────────────────────────────────────────────┘
```

## Key Components

### SqLiteCacheRepository

Primary cache repository implementing both sync and async operations.

**Constructors:**
```csharp
new SqLiteCacheRepository()                           // Default config, temp db
new SqLiteCacheRepository(string dbPath)              // Custom db path
new SqLiteCacheRepository(SqLiteConfiguration config) // Full config
```

**Core Methods:**

| Method | Purpose | Thread-Safe |
|--------|---------|-------------|
| `GetOrSet<T>(Func<T>, object, TimeSpan, bool)` | Get from cache or compute and store | Yes |
| `GetAsync<T>(Func<Task<T>>, object, TimeSpan, bool)` | Async version | Yes |
| `GetLast<T>(string cacheKey)` | Retrieve most recent cached value | Yes |
| `SaveCacheHistory(object)` | Manually cache an object | Yes |
| `DeleteCacheHistory(long id)` | Remove specific cache entry | Yes |
| `CleanCacheHistory()` | Purge all expired entries | Yes |
| `GetAllCacheHistories()` | List all cache entries | Yes |
| `GetCacheInformations()` | Get cache metadata | Yes |

### ISqLiteCacheRepository Interface

Defines contract for cache operations:

```csharp
public partial interface ISqLiteCacheRepository
{
    // Configuration
    string AssemblyFileVersion { get; }
    SqLiteConfiguration SqLiteConfiguration { get; }
    
    // Cache Operations
    T GetOrSet<T>(Func<T> getItemCallBack, object dependsOn, TimeSpan duration, bool isDataChanged = false)
    T GetLast<T>(Func<T> getItemCallBack, object dependsOn)
    T GetLast<T>(object dependsOn)
    OperationStatus SaveCacheHistory(object cacheObj)
    
    // Management
    OperationStatus DeleteCacheHistory(long historyId)
    OperationStatus DeleteCacheHistories(Expression<Func<CacheHistory, bool>> predicate)
    OperationStatus CacheHistoryDbClean(string dataType)
    List<CacheInformation> GetCacheInformations()
    List<CacheInformation> CleanCacheHistory()
}
```

### CacheHistory Model

Entity storing cached data with expiration:

```csharp
[Serializable]
public class CacheHistory
{
    [Key] public Int64 Id { get; set; }
    public DateTime CacheToDateTime { get; set; }      // Expiration datetime
    public double CacheToUnixTime { get; set; }        // Unix timestamp expiration
    public DateTime TimeRangeStart { get; set; }       // Index: IX_TimeRangeStart
    public DateTime TimeRangeEnd { get; set; }         // Index: IX_TimeRangeEnd
    [Index("IX_DataType")] public string DataType { get; set; }
    public string Data { get; set; }                   // JSON data (non-serializable)
    public byte[] DataCompress { get; set; }           // Serialized/compressed data
}
```

### SqLiteConfiguration

Manages cache settings and database path:

```csharp
public class SqLiteConfiguration
{
    public TimeSpan CacheMemoryTimeSpan { get; set; }  // Memory cache duration (default: 5s)
    public TimeSpan CacheDbTimeSpan { get; set; }      // DB cache duration (default: 2min)
    public string DbPath { get; set; }                 // Database file path
    public IDbContextScopeFactory DbContextScopeFactory { get; }
    public IAmbientDbContextLocator AmbientDbContextLocator { get; }
}
```

## Data Serialization Strategy

Repository uses dual serialization approach:

1. **Serializable Types**: Binary serialization via `NetSerializer`
   ```csharp
   obj.GetType().IsSerializable ? obj.ToSerializer() : ...
   ```

2. **Non-Serializable Types**: JSON + Gzip compression
   ```csharp
   obj.ToJsonNullIgnore().GzipCompress()
   ```

Deserialization mirrors this logic in reverse.

## Concurrency Model

Thread-safe operations using:

- `SemaphoreSlim` (max 5 concurrent operations)
- `lock` statements for critical sections
- `runningFuncAsync` list prevents duplicate concurrent executions
- Separate semaphores for save operations

```csharp
private readonly SemaphoreSlim semaphoreSlim = new SemaphoreSlim(5);
private readonly SemaphoreSlim saveSemaphoreSlim = new SemaphoreSlim(5);
private readonly object CacheLockObject = new object();
```

## Async vs Scope Pattern

Two async patterns available:

1. **Direct Async**: Uses shared `DbContext` via ambient locator
2. **Scope Async**: Creates isolated `DbContextScope` for each operation

```csharp
// Direct async (uses ambient context)
await repository.GetAsync(callback, dependsOn, duration);

// Scope async (isolated context)
await repository.GetScopeAsync(callback, dependsOn, duration);
```

## Database Initialization

Uses `SQLite.CodeFirst` for code-first database creation:

```csharp
protected override void OnModelCreating(DbModelBuilder modelBuilder)
{
    var sqliteConnectionInitializer = 
        new SqliteCreateDatabaseIfNotExists<SqLiteCacheDbContext>(modelBuilder);
    Database.SetInitializer(sqliteConnectionInitializer);
}
```

## Integration Points

### Incoming Dependencies

- **Foreshow.Helper.Model**: `OperationStatus`, `CacheInformation`
- **Foreshow.Helper.Repository**: `RepositoryBase<T>`, `IDbContextScopeFactory`, `IAmbientDbContextLocator`
- **Foreshow.Helper**: Extension methods (`ToJson`, `HashSha1`, `GzipCompress`, etc.)

### Outgoing Usage

Consumers include:
- `ScomRepository` (SCOM monitoring)
- `NagiosRepository` (Nagios monitoring)
- `FsDashboardRepository` (Dashboard caching)

## Usage Examples

### Basic Caching

```csharp
var cache = new SqLiteCacheRepository(@"C:\cache\app.db");

// Cache configuration for 5 minutes
var config = cache.GetOrSet(
    () => LoadConfiguration(),
    "AppConfig",
    TimeSpan.FromMinutes(5)
);

// Force refresh
var freshConfig = cache.GetOrSet(
    () => LoadConfiguration(),
    "AppConfig",
    TimeSpan.FromMinutes(5),
    isDataChanged: true
);
```

### Async Operations

```csharp
var cache = new SqLiteCacheRepository(@"C:\cache\app.db");

var data = await cache.GetAsync(
    async () => await FetchDataFromApi(),
    "ApiData",
    TimeSpan.FromMinutes(10)
);
```

### Manual Cache Management

```csharp
// Save arbitrary object
cache.SaveCacheHistory(myObject);

// Get cache statistics
var info = cache.GetCacheInformations();

// Clean expired entries
var result = cache.CleanCacheHistory();

// Delete specific entry
cache.DeleteCacheHistory(12345);
```

## Configuration

Default settings:
- Memory cache: 5 seconds
- Database cache: 2 minutes
- Database location: `%TEMP%\cache.db`

Custom configuration:
```csharp
var config = new SqLiteConfiguration(@"C:\custom\path\cache.db")
{
    CacheMemoryTimeSpan = TimeSpan.FromSeconds(30),
    CacheDbTimeSpan = TimeSpan.FromMinutes(5)
};

var cache = new SqLiteCacheRepository(config);
```

## Error Handling

All operations return `OperationStatus` with success/failure details:

```csharp
var result = cache.DeleteCacheHistory(12345);
if (!result.Status)
{
    // Handle error: result.Message contains details
}
```

Exceptions are logged via log4net and wrapped in `OperationStatus.CreateFromException()`.

## Performance Considerations

- Memory cache layer reduces database hits
- Gzip compression reduces storage size
- Semaphore limits concurrent DB operations
- `VACUUM` command available for database optimization
- Index on `DataType` and `CacheToDateTime` for query performance

## Known Issues

1. **EntityFramework Concurrency**: Multiple async operations on same context throw `NotSupportedException`
2. **Primary Key Conflicts**: Duplicate IDs can occur during concurrent saves
3. **Thread Safety**: Some instance members not guaranteed thread-safe

## Testing

Located in `FSHelper.Repo.SqLiteTests`:
- `SqLiteCacheRepositoryTest`: Basic CRUD operations
- `GetOrSetTest`: Cache hit/miss scenarios
- `GetAsyncTest`: Async operation validation
- `TestKey`: Cache key generation verification