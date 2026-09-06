# Other — Foreshow.Helper-Foreshow.Helper

# Foreshow.Helper Module Documentation

## Overview

Foreshow.Helper là thư viện hỗ trợ đa chức năng cung cấp các tiện ích mở rộng và lớp tiện ích cho các hoạt động phổ biến trong lập trình .NET. Module này bao gồm xử lý bộ nhớ đệm, truy xuất dữ liệu, xử lý chuỗi, thao tác với file, truy cập cơ sở dữ liệu và nhiều tính năng khác.

## Key Components

### AsyncHelper.cs
Lớp hỗ trợ chạy đồng bộ các phương thức bất đồng bộ.

```csharp
public static class AsyncHelper
{
    public static TResult RunSync<TResult>(Func<Task<TResult>> func);
    public static void RunSync(Func<Task> func);
}
```

**Usage:**
```csharp
var result = AsyncHelper.RunSync(() => manager.FindByIdAsync(userId));
```

### Cache - InMemoryCache.cs
Triển khai bộ nhớ đệm trong bộ nhớ với hỗ trợ thread-safe.

```csharp
public class InMemoryCache : ICache
{
    public Task<T> GetAsync<T>(Func<Task<T>> getItemCallback, object dependsOn, TimeSpan duration, ...);
    public T GetOrSet<T>(Func<T> getItemCallback, object dependsOn, TimeSpan duration, ...);
    public T GetOrSetRuntimeData<T>(Func<T> getItemCallback, object dependsOn, ...);
    public List<CacheInformation> CacheStatus();
    public List<CacheInformation> CleanCache(string cacheKey = "");
}
```

### ColorExtensions.cs
Các phương thức mở rộng cho xử lý màu sắc.

```csharp
public static class ColorExtensions
{
    public static string HtmlColor(this Color color);
    public static string GetBlendedColor(this double percentage, string low, string middle, string high);
    public static Color Interpolate(this Color source, Color target, double percentToOne);
    public static Color ToInvertColor(this Color color);
    public static string ToIdealTextColor(this string bgColor, string txColor = "", double nThreshold = 105);
}
```

### CommonExtensions.cs
Các phương thức mở rộng cơ bản cho đối tượng.

```csharp
public static class CommonExtensions
{
    public static bool IsNull(this object source);
    public static bool IsNotNull(this object source);
    public static T TryParse<T>(string value, TryParseHandler<T> handler) where T : struct;
}
```

### CompressHelper.cs
Xử lý nén/giải nén dữ liệu sử dụng Gzip.

```csharp
public static class CompressHelper
{
    public static byte[] GzipCompress(this string source);
    public static byte[] GzipCompress(this byte[] data);
    public static byte[] GzipDecompress(this byte[] data);
    public static string GzipDecompressToString(this byte[] data);
}
```

### ConcurrentQueueExtensions.cs
Xử lý hàng đợi đồng thời.

```csharp
public static class ConcurrentQueueExtensions
{
    public static void Clear<T>(this ConcurrentQueue<T> queue);
}
```

### DB - SqlHelper.cs
Hỗ trợ thao tác với SQL Server.

```csharp
public class SqlHelper : ISQLHelper
{
    public OperationStatus CreateStoreProcedure(string storeProcedure);
    public OperationStatus CheckSPFunctionsExist(List<string> spNames);
    public OperationStatus DropStoreProcedure(List<string> spNames);
    public OperationStatus DropFunctions(List<string> functionNames);
    public OperationStatus ExecuteNonQuery(string tsql);
}
```

### DataTableExtensions.cs
Chuyển đổi và xử lý DataTable.

```csharp
public static class DataTableExtensions
{
    public static IEnumerable<dynamic> AsDynamicEnumerable(this DataTable table);
    public static List<dynamic> ToDynamic(this DataTable dt);
    public static DataTable ToDataTable<T>(this IEnumerable<T> source, bool noColumnName = true, params string[] lstOfFields);
}
```

### DebugExtensions.cs
Ghi log và debug.

```csharp
public static class DebugExtensions
{
    public static void ToLoggerDebug(this object obj, string message, params object[] args);
    public static void ToLoggerWarn(this object obj, string message, params object[] args);
    public static void ToLoggerError(this object obj, string message, params object[] args);
    public static void PrintConsole(this object obj, string message);
}
```

### HttpClientExtensions.cs
Mở rộng HttpClient.

```csharp
public static class HttpClientExtensions
{
    public const string MimeJson = "application/json";
    public static Task<HttpResponseMessage> PatchAsync(this HttpClient client, string requestUri, HttpContent content);
    public static Task<string> PostAsync(this string url, string postData = "", string format = "application/json", double timeoutSec = 30);
    public static Task<string> GetAsync(this string url, string query = "", string format = "application/json", double timeoutSec = 30);
}
```

### IEnumerableExtensions.cs
Xử lý collection đa dạng.

```csharp
public static class IEnumerableExtensions
{
    public static HashSet<T> ToHashSet<T>(this IEnumerable<T> source);
    public static IEnumerable<T> Flatten<T>(this IEnumerable<T> items, Func<T, IEnumerable<T>> getChildren);
    public static List<T> ApplySort<T>(this IEnumerable<T> source, string sort, string splitBy = ",");
    public static string ToDelimitedString<T>(this IEnumerable<T> source);
}
```

### JsonExtensions.cs
Xử lý JSON.

```csharp
public static class JsonExtensions
{
    public static string ToSafeJson(this string sIn);
    public static string XmlToJson(this string xml);
    public static string JsonToXml(this string json);
    public static T FromJson<T>(this string jsonString);
    public static Dictionary<string, string> ParseObjectProperties(this object obj, string paramName = "", string splitWith = ".");
}
```

### StringExtensions.cs
Xử lý chuỗi.

```csharp
public static class StringExtensions
{
    public static string FormatString(this string format, params object[] args);
    public static string ToUtf8(this string sIn);
    public static string ToSafeJson(this string sIn);
    public static string WildcardToRegex(string pattern);
}
```

### Windows/FileHelper.cs
Thao tác với file hệ thống.

```csharp
public class FileHelper : IFileHelper
{
    public OperationStatus DeleteFile(string filePath);
    public OperationStatus SaveToFile(string filePath, string content);
    public bool IsFileLocked(string filePath);
    public long GetFileSizeOnDisk(string filePath);
}
```

## Architecture Flow

```mermaid
graph TD
    A[Consumer Code] --> B[InMemoryCache]
    A --> C[AsyncHelper]
    A --> D[SqlHelper]
    A --> E[HttpClientExtensions]
    B --> F[MemoryCache System.Runtime.Caching]
    B --> G[ConcurrentDictionary]
    D --> H[SqlConnection]
    E --> I[HttpClient]
    J[Foreshow.Helper.Model] --> B
    J --> D
    K[log4net] --> B
    K --> C
    K --> D
    K --> E
```

## Dependencies

- **log4net**: Ghi log
- **Newtonsoft.Json**: Xử lý JSON
- **System.Runtime.Caching**: Bộ nhớ đệm
- **System.Data.SqlClient**: Truy cập SQL Server
- **System.Net.Http**: HTTP client

## Integration Points

Module được sử dụng rộng rãi trong các thành phần khác nhau:

- **Cache**: Dùng trong các repository pattern để caching dữ liệu
- **DB**: Hỗ trợ quản lý stored procedures và functions
- **HttpClient**: Gọi API bên ngoài
- **FileHelper**: Xử lý file log và dữ liệu

## Configuration

Log được cấu hình qua `FSHelper.Log.config`:

```xml
<log4net>
  <appender name="Console" type="log4net.Appender.ConsoleAppender">
    <layout type="log4net.Layout.PatternLayout">
      <conversionPattern value="[%date] %5level [%thread] - %message%newline" />
    </layout>
  </appender>
  <root>
    <level value="DEBUG" />
    <appender-ref ref="Console" />
  </root>
</log4net>
```