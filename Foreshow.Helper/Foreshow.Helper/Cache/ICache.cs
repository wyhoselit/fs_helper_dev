using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Foreshow.Helper.Model;

namespace Foreshow.Helper
{
    #region

    using System;
    using System.Threading.Tasks;

    #endregion

    public interface ICache
    {
        //http://stackoverflow.com/questions/343899/how-to-cache-data-in-a-mvc-application/349111#349111
        List<CacheInformation> CleanCache(string cacheKey = "");
        List<CacheInformation> CacheStatus();

        Task<T> GetAsync<T>(Func<Task<T>> getItemCallback, object dependsOn, TimeSpan duration,
            bool dataChanged = false,
            bool traceLog = false)
            where T : class, new();

        Task<T> GetAsync<T>(Func<Task<T>> getItemCallback, object dependsOn, TimeSpan duration,
            CancellationToken ct,
            bool dataChanged = false,
            bool traceLog = false)
            where T : class, new();

        T GetCacheDataAsync<T>(Func<Task<T>> getItemCallback, object dependsOn,
            bool traceLog = false)
            where T : class, new();

        T GetCacheData<T>(Func<T> getItemCallback, object dependsOn,
            bool traceLog = false)
            where T : class, new();

        T GetOrSet<T>(Func<T> getItemCallback, object dependsOn, TimeSpan duration, bool dataChanged = false,
            bool traceLog = false)
            where T : class, new();

        T GetOrSet<T>(string cacheKey, Func<T> getItemCallback, TimeSpan duration) where T : class;

        Task<T> SetAsync<T>(Func<Task<T>> getItemCallback, object dependsOn, TimeSpan duration,
            CancellationToken ct,
            bool dataChanged = false,
            bool traceLog = false)
            where T : class, new();

        T Set<T>(Func<T> getItemCallback, object dependsOn, TimeSpan duration, bool dataChanged = false,
            bool traceLog = false)
            where T : class, new();

        string GetCacheKey<T>(Func<T> itemCallback, object dependsOn) where T : class;

        T GetOrSetRuntimeData<T>(Func<T> getItemCallback,
            object dependsOn,
            bool traceLog = false)
            where T : class, new();

        T GetOrUpdateRuntimeData<T>(Func<T> getItemCallback,
            object dependsOn,
            bool traceLog = false)
            where T : class, new();

        T GetRuntimeData<T>(
            object dependsOn,
            bool traceLog = false)
            where T : class, new();

        string GetCacheKey(object dependsOn);
        void Dispose();
        ConcurrentDictionary<string, Lazy<object>> GetAllRuntimeData { get; }
    }
}