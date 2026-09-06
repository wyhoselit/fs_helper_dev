# Foreshow.Helper — Foreshow.Helper-FSHelper

# FSHelper.Repo.SqLite — SQLite Cache Repository

## Purpose

Persistent, thread-safe caching layer backed by SQLite + Entity Framework 6. Provides synchronous, asynchronous, and `DbContextScope`-based APIs for storing/retrieving arbitrary objects with TTL expiration, automatic cleanup, and in-memory L2 cache.

---

## Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    SqLiteCacheRepository                    │
├─────────────┬─────────────┬─────────────┬───────────────────┤
│   Sync API  │  Async API  │  Scope API  │  Core/Config      │
├─────────────┼─────────────┼─────────────┼───────────────────┤
│ GetOrSet    │ GetAsync    │ GetScopeAsync│ SqLiteConfiguration│
│ GetLast     │ GetLastAsync│ GetLastScope│ DbContextScope    │
│ SaveCache   │ GetAllAsync │ GetAllScope │ AmbientDbContext  │
│ CleanCache  │ SaveAsync   │ SaveScope   │ InMemoryCache (L2)│
└─────────────┴─────────────┴─────────────┴───────────────────┘
                           │
                           ▼
              ┌─────────────────────────┐
              │   SqLiteCacheDbContext  │
              │   (EF6 + SQLite)        │
              └───────────┬─────────────┘
                          │
                          ▼
              ┌─────────────────────────┐
              │      CacheHistory       │
              │  (Id, DataType,         │
              │   DataCompress,         │
              │   CacheToDateTime,      │
              │   TimeRangeStart/End)   │
              └─────────────────────────┘
```

---

## Key Components

### SqLiteCacheRepository (partial class across 4 files)

| File | Responsibility |
|------|----------------|
| `SqLiteCacheRepository.Core.cs` | Construction, configuration, `DbContext` access via ambient scope |
| `SqLiteCacheRepository.cs` | Sync API: `GetOrSet`, `GetLast`, `SaveCacheHistory`, `CleanCacheHistory`, `DeleteCacheHistories` |
| `SqLiteCacheRepository.Async.cs` | Async API: `GetAsync`, `GetLastAsync`, `GetAllCacheHistoriesAsync`, `SaveDbCacheAsync` |
| `SqLiteCacheRepository.Scope.Async.cs` | `DbContextScope`-based API: `GetScopeAsync`, `GetLastScopeAsync`, `GetAllCacheHistoriesScopeAsync` |

**Thread safety**: `SemaphoreSlim` (async), `lock` (sync), per-key running-trackers to prevent duplicate execution.

### SqLiteCacheDbContext

EF6 `DbContext` with `SQLite.CodeFirst` initializer. Connection string built at runtime from `SqLiteConfiguration.DbPath` using `SQLiteDateFormats.UnixEpoch` + `DateTimeKind.Utc`.

### CacheHistory (model)

```csharp
Id (PK, Identity)
DataType (indexed)          // cache key (SHA1 of callback+dependsOn)
DataCompress (byte[])       // GZip-compressed JSON or binary serializer
CacheToDateTime             // expiration (wall clock)
CacheToUnixTime (indexed)   // expiration (unix seconds)
TimeRangeStart/End (indexed)// optional query range
```

### SqLiteConfiguration

```csharp
DbPath                      // SQLite file path (auto-creates directory)
CacheMemoryTimeSpan         // L2 in-memory cache TTL (default 5s)
CacheDbTimeSpan             // Default DB cache TTL (default 2min)
DbContextScopeFactory       // Injected (default new)
AmbientDbContextLocator     // Injected (default new)
```

### FsHelperCacheExtensions

- `ToCacheHistory(obj, dataType, duration)` — serializes + compresses object
- `DeleteWhere<TEntity>(context, predicate)` — bulk delete helper
- `RemoveRange<TEntity>(dbSet, predicate)` — safe RemoveRange with logging

---

## Cache Key Generation

```csharp
// From callback + dependsOn
GetCacheKey<T>(Func<T> callback, object dependsOn)
  → dependsOn.ToJsonNullIgnore().HashSha1()  // if dependsOn has content
  → callback.GetType().FullName.HashSha1()   // otherwise
```

**Key is SHA1 of JSON-serialized `dependsOn`** (or callback type name). Ensures deterministic, collision-resistant keys.

---

## Data Flow: GetOrSet (Sync)

```
GetOrSet(callback, dependsOn, duration, isDataChanged)
    │
    ├─► cacheKey = GetCacheKey(callback, dependsOn)
    │
    ├─► if !isDataChanged: item = GetDbCacheData(cacheKey)
    │       │
    │       ├─► GetAllCacheHistories()  (L2 cached 5s)
    │       ├─► Filter: DataType==key && CacheToUnixTime >= now
    │       └─► Deserialize: DataCompress → T
    │
    ├─► if item == null:
    │       ├─► if key in currentFunc (running): return GetLastCacheData(key)
    │       ├─► lock(currentFunc) add key
    │       ├─► lock(CacheLockObject)
    │       │       ├─► item = callback()
    │       │       ├─► if item != null: SaveDbCacheHistoryKey(key, item, duration)
    │       │       └─► else: item = GetLastCacheData(key)
    │       └─► lock(currentFunc) remove key
    │
    └─► return item
```

**SaveDbCacheHistoryKey**:
1. `obj.ToCacheHistory(key, duration)` → `CacheHistory` (compressed)
2. `DataContext.CacheHistory.Add(history)`
3. `CacheHistoryDbClean(key)` — deletes expired entries for same `DataType`
4. `SaveDbCache()` → `DataContext.SaveChanges()` + `UpdateAllCacheHistories()`

---

## Async & Scope Variants

| Variant | Concurrency Control | DbContext Lifetime |
|---------|---------------------|-------------------|
| **Sync** | `lock(CacheLockObject)` + `currentFunc` tracker | Ambient (via `DbContextScope`) |
| **Async** | `SemaphoreSlim(5)` + `runningFuncAsync` tracker | Ambient (same as sync) |
| **Scope** | `SemaphoreSlim(1)` + `_runningFuncScopeAsync` | **New scope per operation** (`Create()` / `CreateReadOnly()`) |

**Scope API** creates its own `DbContextScope` — useful when no ambient scope exists (e.g., background tasks).

---

## Expiration & Cleanup

- **Per-entry**: `CacheToUnixTime` / `CacheToDateTime` set at save (`DateTime.Now + duration`)
- **Read-time filter**: `GetDbCacheData` only returns entries where `CacheToUnixTime >= now`
- **Write-time cleanup**: `CacheHistoryDbClean(dataType)` deletes `CacheToUnixTime < now-1s` for that `DataType`
- **Full clean**: `CleanCacheHistory()` → `DELETE FROM CacheHistory` + `VACUUM`

---

## Serialization Strategy

```csharp
// ToCacheHistory (FsHelperCacheExtensions)
typeof(T).IsSerializable
    ? obj.ToSerializer()           // NetSerializer binary
    : obj.ToJsonNullIgnore().GzipCompress()  // JSON → GZip

// GetDbCacheData / GetLastCacheData
typeof(T).IsSerializable
    ? bytes.FromSerializer<T>()
    : bytes.GzipDecompressToString().FromJson<T>()
```

**`IsSerializable` check** — uses `[Serializable]` attribute on `T`.

---

## Integration Points

### Consumers (incoming calls)

| Consumer | Usage |
|----------|-------|
| `NagiosRepository` | Cache Nagios health/performance queries |
| `ScomRepository` | Cache SCOM performance data |
| `FsDashboardEngine` / `FsDashboardRepository` | Dashboard cache status, clean operations |

### Dependencies (outgoing calls)

| Dependency | Purpose |
|------------|---------|
| `Foreshow.Helper.Model.OperationStatus` | Result wrapper for all mutating ops |
| `Foreshow.Helper.Model.CacheInformation` | Cache metadata for `GetCacheInformations` |
| `Foreshow.Helper.Cache.InMemoryCache` | L2 runtime cache (`GetOrSetRuntimeData`) |
| `Foreshow.Helper.Repository.Entity.DbContextScopeFactory` | Ambient DbContext management |
| `Foreshow.Helper.Repository.Entity.AmbientDbContextLocator` | Retrieve ambient `SqLiteCacheDbContext` |

---

## Configuration

**app.config** — binding redirects for `System.Data.SQLite` (1.0.105.2) and `MySql.Data` (6.9.9.0).

**packages.config** — EF 6.1.3, log4net 2.0.8, SQLite.CodeFirst 1.3.2.19, System.Data.SQLite.Core.MSIL 1.0.105.2, TimePeriodLibrary.NET 2.1.1.

**Post-build** — copies output to `..\Release.Packages\FsLibs.Repo.SQLite` (strips PDBs, XML, de/ folder, vshost files).

---

## Known Issues / Gotchas

1. **EF async reentrancy** — `GetAllCacheHistoriesAsync` wraps sync call in `Task.Run` to avoid "second operation started on this context" errors. Scope API avoids this by using fresh scopes.

2. **Duplicate PK on SaveChanges** — logged in comments; occurs when `SaveChanges` commits but object context update fails. Mitigated by `UpdateAllCacheHistories()` after save.

3. **`typeof(T).GetType().IsSerializable` bug** — in `GetDbCacheDataScopeAsync` and `GetLastCacheDataScopeAsync`: should be `typeof(T).IsSerializable` (current code checks `Type.GetType()` which is always `RuntimeType`).

4. **No vacuum on async/scope delete** — sync `CleanCacheHistory` runs `VACUUM`; async/scope variants skip it.

5. **L2 cache key collision** — `GetAllCacheHistories` uses hardcoded key `"GetAllCacheHistories"` in `InMemoryCache`; multiple repo instances share same L2 entry.

---

## Usage Examples

### Sync (most common)

```csharp
var repo = new SqLiteCacheRepository(@".\db\cache.db");

var config = repo.GetOrSet(
    () => LoadExpensiveConfig(),
    "config-key",
    TimeSpan.FromMinutes(10)
);
```

### Async (ASP.NET Core, etc.)

```csharp
var data = await repo.GetAsync(
    () => FetchFromApiAsync(),
    "api-key",
    TimeSpan.FromMinutes(5),
    cancellationToken
);
```

### Scope (background worker, no ambient scope)

```csharp
var data = await repo.GetScopeAsync(
    () => FetchFromDbAsync(),
    "db-key",
    TimeSpan.FromHours(1)
);
```

### Cache inspection

```csharp
var infos = repo.GetCacheInformations();  // List<CacheInformation>
repo.CleanCacheHistory();                 // nukes everything + VACUUM
```

---

## Testing

`SqLiteCacheRepositoryTests.cs` — basic CRUD, `GetOrSet`, `GetAsync`, scope async, key generation. Runs against temporary `.\db\cache.db` (deleted on `TestInitialize`).

---

## Extending

- **New serialization**: modify `FsHelperCacheExtensions.ToCacheHistory` + deserialization in `GetDbCacheData*`
- **Custom cleanup policy**: override `CacheHistoryDbClean` / `CacheHistoryDbCleanAsync` / `CacheHistoryDbCleanScopeAsync`
- **Different DbContext**: inherit `SqLiteCacheDbContext`, update `SqLiteConfiguration` connection builder