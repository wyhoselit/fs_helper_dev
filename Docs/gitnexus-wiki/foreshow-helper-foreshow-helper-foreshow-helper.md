# Foreshow.Helper — Foreshow.Helper-Foreshow.Helper

# Foreshow.Helper

Foreshow.Helper provide utility extensions, caching abstractions, SQL management tools, HTTP extensions, and data formatting pipelines across .NET applications. Target framework: .NET Framework 4.5.2.

```mermaid
graph TD
    App[Consumers / Web Modules] --> Helper[Foreshow.Helper]
    Helper --> Cache[InMemoryCache / ICache]
    Helper --> DB[SqlHelper / ISQLHelper]
    Helper --> HTTP[HttpClientExtensions]
    Helper --> Data[Data & LINQ Extensions]
    Helper --> Serialization[Json & Compression Helper]
    DB --> SQL[(SQL Server)]
    Cache --> MemCache[(MemoryCache / RuntimeData)]
```

---

## Core Components

### 1. Caching (`ICache`, `InMemoryCache`)

Thread-safe caching wrapper over `System.Runtime.Caching.MemoryCache` and `ConcurrentDictionary<string, Lazy<object>>`.

- **`GetOrSet<T>` / `GetAsync<T>`**: Fetch item from memory cache. Execute fallback delegate on cache miss. Synchronous methods use object lock; async methods limit concurrency via `SemaphoreSlim(50)`.
- **`GetOrSetRuntimeData<T>` / `GetOrUpdateRuntimeData<T>`**: Store long-lived objects inside `ConcurrentDictionary` wrapped in `Lazy<object>` using `LazyThreadSafetyMode.PublicationOnly`.
- **`GetCacheKey`**: Generate SHA-1 hash from JSON representation of callback target or dependency object (`dependsOn.ToJson().HashSha1()`).
- **`CleanCache` / `CacheStatus`**: Purge keys, return `List<CacheInformation>` diagnostics.

```csharp
ICache cache = new InMemoryCache();
var result = cache.GetOrSet(
    () => repo.GetOrder(orderId), 
    new { orderId }, 
    TimeSpan.FromMinutes(10)
);
```

---

### 2. Async Execution (`AsyncHelper`)

Bridge async execution into synchronous contexts without deadlock.

- **`RunSync(Func<Task>)`**: Execute async task synchronously via dedicated `TaskFactory` configured with `TaskScheduler.Default`.
- **`RunSync<TResult>(Func<Task<TResult>>)`**: Execute async task returning value synchronously via `Unwrap().GetAwaiter().GetResult()`.

```csharp
var user = AsyncHelper.RunSync(() => userManager.FindByIdAsync(userId));
```

---

### 3. Database Management (`ISQLHelper`, `SqlHelper`)

Execute raw T-SQL and manage SQL Server database objects.

- **`ExecuteNonQuery(string tsql)`**: Open `SqlConnection` via `DBSetting`, split batch on regex `@"GO\r\n|GO\n|GO\s+\n|GO\s+\r\n"`, execute commands sequentially. Return `OperationStatus`.
- **`CheckSPFunctionsExist(List<string> spNames)`**: Query `sysobjects` where `type in ('P', 'TF', 'FN', 'IF')`. Match database procedures against query list.
- **`DropStoreProcedure(List<string> spNames)`**: Issue conditional `DROP PROCEDURE` queries, verify removal via `CheckSPFunctionsExist`.
- **`DropFunctions(List<string> functionNames)`**: Issue conditional `DROP FUNCTION` queries, verify removal via `CheckSPFunctionsExist`.

---

### 4. HTTP Extensions (`HttpClientExtensions`)

Wrapper extensions for `HttpClient` and raw URL strings with auto-timeout handling.

- **`PatchAsync`**: Send HTTP PATCH method request with provided `HttpContent` and `CancellationToken`.
- **`PostAsync` / `GetAsync` (on `string url`)**: Initialize `HttpClient`, apply MIME accept header, dispatch request, return response body string.
- **`GetAsyncOperationStatus(string url, ...)`**: Send GET request, wrap HTTP status code and response payload in `OperationStatus` instance.

---

### 5. Collection & Data Transformations

#### `IEnumerableExtensions`
- **`Flatten<T>` / `Expand<T>`**: Traverse hierarchical tree structures non-recursively using internal `Stack<T>`.
- **`FlattenWithLevel<T>`**: Traverse tree and output `Tuple<T, int>` representing item and depth.
- **`ApplySort<T>`**: Parse comma-delimited sort strings (`"Name, -CreatedDate"`) using Dynamic LINQ.
- **`InSetsOf<T>(int max)`**: Partition enumerable into batches of size `max`.
- **`To2DArray<T>`**: Project object collections into 2D multi-dimensional arrays (`object[,]` or `string[,]`).

#### `DataTableExtensions`
- **`AsDynamicEnumerable`**: Wrap `DataRow` inside internal `DynamicRow : DynamicObject` for dynamic property member access.
- **`ToDynamic`**: Convert `DataTable` to `List<dynamic>` using `ExpandoObject`.
- **`ToDataTable<T>`**: Convert generic sequence into `DataTable` with data shaping over target properties.

#### `ConcurrentQueueExtensions`
- **`Clear<T>`**: Drain `ConcurrentQueue<T>` via repeated `TryDequeue` loop.

---

### 6. JSON, Serialization & Compression

#### `JsonExtensions`
- **`FromJson<T>`**: Deserialize string using `JsonSerializerSettings` with `CamelCasePropertyNamesContractResolver`.
- **`JsonCompare`**: Serialize two objects to JSON and compare identity.
- **`ParseJsonProperties` / `ParseJsonArray`**: Flatten nested `JObject` / `JArray` structures into flattened key-value dictionary (`Dictionary<string, string>`).
- **`XmlToJson` / `JsonToXml`**: Bidirectional conversion between XML strings and JSON strings using `XmlDocument` and `JsonConvert`.
- **`ToNestJsonObjectCsv`**: Flatten complex JSON objects into tabular CSV string format.

#### `CompressHelper`
- **`GzipCompress`**: Compress UTF-8 string or raw byte array into gzip `byte[]` via `GZipStream`.
- **`GzipDecompress` / `GzipDecompressToString`**: Decompress gzip `byte[]` back to byte array or UTF-8 string.

---

### 7. Utility & Visual Helpers

- **`ColorExtensions`**:
  - `HtmlColor`: Convert `System.Drawing.Color` to HTML hex code.
  - `GetBlendedColor`: Linear interpolation between low, middle, and high colors based on percentage.
  - `ToIdealTextColor`: Calculate contrast background luminance delta `(R*0.299 + G*0.587 + B*0.114)`. Return inverted text color if threshold fails.
- **`CommonHelper` / `ICommonHelper`**:
  - `GetRunTime(Action)`: Return execution duration in milliseconds using `Stopwatch`.
  - `MeasureRunTimeLog<T>(Func<T>)`: Execute delegate, log duration via log4net, return result.
  - `CopyStream(Stream input, Stream output)`: Buffered 8KB block stream copy.
- **`DebugExtensions`**: Log object state as JSON ignoring nulls to log4net (`ToLoggerDebug`, `ToLoggerWarn`, `ToLoggerError`) or `Console.WriteLine` (`PrintConsole`).