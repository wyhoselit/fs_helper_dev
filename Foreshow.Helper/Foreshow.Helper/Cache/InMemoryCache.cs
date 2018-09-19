using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Caching;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper.Model;
using log4net;

namespace Foreshow.Helper
{

    #region

    #endregion

    /// <summary>
    ///     Usage:
    ///     var order = _cache.GetOrSet(
    ///     () => _session.Set
    ///     <Order>
    ///         ().SingleOrDefault(o => o.Id == orderId)
    ///         , new { id = orderId }
    ///         , TimeSpan.Minute(10)
    ///         );
    ///         cacheProvider.GetOrSet("cache key", (delegate method if cache is empty));
    ///         var products=cacheService.GetOrSet("catalog.products", ()=>productRepository.GetAll())
    /// </summary>
    public class InMemoryCache : ICache
    {
        //http://stackoverflow.com/questions/343899/how-to-cache-data-in-a-mvc-application/349111#349111
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly object CacheLockObject = new object();

        private ConcurrentDictionary<string, Lazy<object>> _runtimeData =
            new ConcurrentDictionary<string, Lazy<object>>(StringComparer.Ordinal);

        private MemoryCache _cache;
        private readonly SemaphoreSlim semaphoreSlim = new SemaphoreSlim(50);

        public InMemoryCache()
            : this(Guid.NewGuid().ToString())
        {
        }

        public InMemoryCache(string name)
        {
            Logger.Debug($"InMemoryCache: {name}");
            _cache = new MemoryCache(name);
        }
        //public InMemoryCache(MemoryCache cache)
        //{
        //    if(cache == null)
        //    {
        //        Logger.Warn("InMemoryCache: MemoryCache is null create newGuid");
        //        _cache = new MemoryCache(Guid.NewGuid().ToString());
        //    }
        //    Logger.Warn($"InMemoryCache: MemoryCache={cache.Name}");
        //    _cache = cache;
        //}

        public List<CacheInformation> CleanCache(string cacheKey = "")
        {
            var cacheKeys = _cache.Select(kvp => kvp.Key).ToList();
            foreach (var key in cacheKeys)
            {
                if (cacheKey.IsEmpty() || key == cacheKey)
                    _cache.Remove(key);
            }
            _runtimeData.Clear();
            return CacheStatus();
        }

        public ConcurrentDictionary<string, Lazy<object>> GetAllRuntimeData => _runtimeData;

        public List<CacheInformation> CacheStatus()
        {
            var cacheInfo =
                _cache.Select(kvp => kvp.Key).OrderBy(o => o)
                    .Select(c => new CacheInformation
                    {
                        DataId = c,
                        CacheType = "MemCache"
                    })
                    .ToList();
            cacheInfo.AddRange(
                _runtimeData.Select(k => k.Key).OrderBy(o => o)
                    .Select(c => new CacheInformation
                    {
                        DataId = c,
                        CacheType = "MemData"
                    })
                );

            return cacheInfo;
        }

        public async Task<T> GetAsync<T>(Func<Task<T>> getItemCallback, object dependsOn, TimeSpan duration,
            bool dataChanged = false,
            bool traceLog = false)
            where T : class, new()
        {
            return await GetAsync(getItemCallback, dependsOn, duration, new CancellationToken(), dataChanged, traceLog);
        }

        public async Task<T> GetAsync<T>(Func<Task<T>> getItemCallback, object dependsOn, TimeSpan duration,
            CancellationToken ct,
            bool dataChanged = false,
            bool traceLog = false)
            where T : class, new()
        {
            //http://stackoverflow.com/questions/31831860/async-threadsafe-get-from-memorycache
            var cacheKey = GetCacheKey(getItemCallback, dependsOn);
            if (traceLog)
            {
                var debug = _cache.Get(cacheKey) as T;
                Logger.Debug(
                    $"Mem:GetAsync: {cacheKey},datachange: {dataChanged}, depend:{dependsOn.ToJson()} {debug?.ToJson()}");
            }

            var item = (dataChanged) ? null : _cache.Get(cacheKey) as T;

            if (item == null)
            {
                item = await SetAsync(getItemCallback, dependsOn, duration, ct, dataChanged, traceLog);
            }
            return item;
        }

        public T GetCacheDataAsync<T>(Func<Task<T>> getItemCallback, object dependsOn,
            bool traceLog = false)
            where T : class, new()
        {
            var cacheKey = GetCacheKey(getItemCallback, dependsOn);
            if (traceLog)
            {
                Logger.Debug($"Mem:GetCacheDataAsync: InMemory: {_cache.Select(k => k.Key).ToJson()}");
                var debug = _cache.Get(cacheKey) as T;
                Logger.Debug(
                    $"Mem:GetCacheDataAsync:{getItemCallback.GetType().FullName + dependsOn.ToJson()}  {cacheKey}, depend:{dependsOn.ToJson()} {debug?.ToJson()}");
            }

            var item = _cache.Get(cacheKey) as T;

            return item;
        }

        public T GetCacheData<T>(Func<T> getItemCallback, object dependsOn,
            bool traceLog = false)
            where T : class, new()
        {
            var cacheKey = GetCacheKey(getItemCallback, dependsOn);

            var item = _cache.Get(cacheKey) as T;
            if (traceLog)
            {
                Logger.Debug($"Mem:GetCacheData: InMemory: {_cache.Select(k => k.Key).ToJson()}");

                Logger.Debug(
                    $"Mem:GetCacheData: {cacheKey}: {item?.ToJson()}");
            }


            return item;
        }

        public T GetOrSet<T>(Func<T> getItemCallback, object dependsOn, TimeSpan duration, bool dataChanged = false,
            bool traceLog = false)
            where T : class, new()
        {
            var cacheKey = GetCacheKey(getItemCallback, dependsOn);
            if (traceLog)
            {
                Logger.Debug($"Mem:GetOrSet: InMemory: {_cache.Select(k => k.Key).ToJson()}");
                var debug = _cache.Get(cacheKey) as T;
                Logger.Debug(
                    $"Mem:GetOrSet: {cacheKey},datachange: {dataChanged}, depend:{dependsOn.ToJson()} {debug?.ToJson()}");
            }

            var item = ((dataChanged) ? null : _cache.Get(cacheKey) as T) ??
                       Set(getItemCallback, dependsOn, duration, dataChanged, traceLog);

            return item;
        }

        public T GetOrSet<T>(string cacheKey, Func<T> getItemCallback, TimeSpan duration) where T : class
        {
            var item = _cache.Get(cacheKey) as T;
            if (item == null)
            {
                lock (CacheLockObject)
                {
                    item = getItemCallback();
                    if (item != null)
                    {
                        _cache.Add(cacheKey, item, DateTime.Now.Add(duration));
                        //Logger.DebugFormat("GetOrSet: # of {0} : {1}/{2}",
                        //    cacheKey,
                        //    _cache.Count(w => w.Key.Equals(cacheKey)),
                        //    _cache.Count()
                        //    );
                    }
                }
            }
            return item;
        }

        public async Task<T> SetAsync<T>(Func<Task<T>> getItemCallback, object dependsOn, TimeSpan duration,
            CancellationToken ct,
            bool dataChanged = false,
            bool traceLog = false)
            where T : class, new()
        {
            var cacheKey = GetCacheKey(getItemCallback, dependsOn);
            if (traceLog)
            {
                Logger.Debug($"Mem:SetAsync: InMemory: {_cache.Select(k => k.Key).ToJson()}");
                Logger.Debug($"SetAsync: {cacheKey},call function waitAsync");
            }
            await semaphoreSlim.WaitAsync();
            try
            {
                if (traceLog)
                {
                    Logger.Debug($"SetAsync: {cacheKey},await callback");
                }
                var item = await getItemCallback();
                if (item != null)
                {
                    if (traceLog)
                    {
                        Logger.Debug(
                            $"SetAsync: {cacheKey},cache until {DateTime.Now.Add(duration).ToString("HH:mm:ss")}");
                    }
                    //update cache?
                    //http://stackoverflow.com/questions/8868486/whats-the-difference-between-memorycache-add-and-memorycache-set
                    _cache.Remove(cacheKey);
                    _cache.Add(cacheKey, item, DateTime.Now.Add(duration));
                    return item;
                    //Logger.DebugFormat("GetAsync: # of {0} : {1}/{2}", 
                    //    cacheKey, 
                    //    _cache.Count(w => w.Key.Equals(cacheKey)),
                    //    _cache.Count()
                    //    );
                }
                else
                {
                    if (traceLog)
                    {
                        Logger.Debug($"SetAsync: {cacheKey}, return null.");
                    }
                    return null;
                }
            }
            finally
            {
                semaphoreSlim.Release();
            }
        }

        public T Set<T>(Func<T> getItemCallback, object dependsOn, TimeSpan duration, bool dataChanged = false,
            bool traceLog = false)
            where T : class, new()
        {
            var cacheKey = GetCacheKey(getItemCallback, dependsOn);
            if (traceLog)
            {
                Logger.Debug($"Mem:Set: InMemory: {_cache.Select(k => k.Key).ToJson()}");
                Logger.Debug($"Set: {cacheKey},call function");
            }
            //http://stackoverflow.com/questions/21269170/locking-pattern-for-proper-use-of-net-memorycache
            lock (CacheLockObject)
            {
                var item = getItemCallback();
                if (item.IsNotNull())
                {
                    if (traceLog)
                    {
                        Logger.Debug($"GetOrSet: Add: {cacheKey}, until {DateTime.Now.Add(duration)}");
                    }
                    //Update Current cache.
                    //http://stackoverflow.com/questions/8868486/whats-the-difference-between-memorycache-add-and-memorycache-set
                    _cache.Remove(cacheKey);
                    _cache.Add(cacheKey, item, DateTime.Now.Add(duration));
                    //Logger.DebugFormat("GetOrSet datachanged: # of {0} : {1}/{2}",
                    //    cacheKey,
                    //    _cache.Count(w => w.Key.Equals(cacheKey)),
                    //    _cache.Count()
                    //    );
                   
                    if (traceLog)
                    {
                        Logger.Debug($"Mem:GetOrSet: InMemory After add: {_cache.Select(k => k.Key).ToJson()}");
                    }
                    return item;

                }
            }
            return null;
        }

        public string GetCacheKey<T>(Func<T> itemCallback, object dependsOn) where T : class
        {
            //return (itemCallback.GetType().FullName + dependsOn.ToJson()).HashSha1();

            if (dependsOn.ToJson().IsEmpty())
            {
                //+ dependsOn.ToJson()
                var methodType = itemCallback.GetType();
                return (methodType.FullName).HashSha1();
            }
            return GetCacheKey(dependsOn);
        }

        public T GetOrSetRuntimeData<T>(Func<T> getItemCallback,
            object dependsOn,
            bool traceLog = false)
            where T : class, new()
        {
            //https://github.com/alastairtree/LazyCache
            //http://reedcopsey.com/2011/01/16/concurrentdictionarytkeytvalue-used-with-lazyt/
            //http://codereview.stackexchange.com/questions/2025/extension-methods-to-make-concurrentdictionary-getoradd-and-addorupdate-thread-s
            //http://dotnetpattern.com/csharp-concurrentdictionary
            //http://stackoverflow.com/questions/34529533/system-lazyt-with-different-thread-safety-mode
            try
            {
                var cacheKey = GetCacheKey(dependsOn);

                var lazy = _runtimeData.GetOrAdd(cacheKey, 
                        new Lazy<object>(getItemCallback,LazyThreadSafetyMode.PublicationOnly));
                return lazy.Value as T;
            }
            catch (Exception exp)
            {
                Logger.Error($"GetOrSetRuntimeData: Error -{dependsOn.ToJson()} ", exp);
            }
            return null;
        }

        public T GetOrUpdateRuntimeData<T>(Func<T> getItemCallback,
            object dependsOn,
            bool traceLog = false)
            where T : class, new()
        {
            try
            {
                var cacheKey = GetCacheKey(dependsOn);

                var lazy = _runtimeData.AddOrUpdate(
                    cacheKey,
                    new Lazy<object>(getItemCallback, LazyThreadSafetyMode.PublicationOnly),
                    (k, oldValue) => new Lazy<object>(getItemCallback, LazyThreadSafetyMode.PublicationOnly));
                return lazy.Value as T;
            }
            catch (Exception exp)
            {
                Logger.Error($"GetOrSetRuntimeData: Error -{dependsOn.ToJson()} ", exp);
            }
            return null;
        }

        public T GetRuntimeData<T>(
            object dependsOn,
            bool traceLog = false)
            where T : class, new()
        {
            try
            {
                var cacheKey = GetCacheKey(dependsOn);

                if (!_runtimeData.ContainsKey(cacheKey)) return null;

                Lazy<object> result;
                _runtimeData.TryGetValue(cacheKey, out result);
                if (traceLog)
                {
                    Logger.Debug($"GetRuntimeData: {dependsOn.ToJson()}: {result?.Value.ToJson().Count()} ");
                }
                return result?.Value as T;
            }
            catch (Exception exp)
            {
                Logger.Info(
                    $"GetRuntimeData: Error - getkey: {GetCacheKey(dependsOn)} From  {_runtimeData.Keys.ToJson()}");
                Logger.Error($"GetRuntimeData: Error -{dependsOn.ToJson()} ", exp);
            }
            return null;
        }

        public string GetCacheKey(object dependsOn)
        {
            return dependsOn.ToJson().HashSha1();
        }

        public void Dispose()
        {
            if(_cache != null)
            {
                //Logger.Debug($"InMemoryCache: _cache.Dispose");
                _cache.Dispose();
                _cache = null;
            }
            if(_runtimeData != null)
            {
                //Logger.Debug($"InMemoryCache:  _runtimeData.Clear");
                _runtimeData.Clear();
                _runtimeData = null;
            }

            GC.SuppressFinalize(this);
        }
    }
}