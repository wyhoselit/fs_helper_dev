using System;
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
        private static readonly object CacheLockObject = new object();
        private readonly MemoryCache _cache;
        private readonly SemaphoreSlim semaphoreSlim = new SemaphoreSlim(50);

        public InMemoryCache()
            :this(Guid.NewGuid().ToString())
        {
            
        }
        public InMemoryCache(string name)
        {
            _cache = new MemoryCache(name);
        }
        public List<CacheInformation> CleanCache(string cacheKey = "")
        {
            var cacheKeys = _cache.Select(kvp => kvp.Key).ToList();
            foreach (var key in cacheKeys)
            {
                if (cacheKey.IsEmpty() || key == cacheKey)
                    _cache.Remove(key);
            }
            return CacheStatus();
        }

        public List<CacheInformation> CacheStatus()
        {
            return _cache.Select(kvp => kvp.Key).OrderBy(o => o)
                .Select(c => new CacheInformation
                {
                    DataId = c,
                    CacheType = "MemCache"
                })
                .ToList();
        }

        public async Task<T> GetAsync<T>(Func<Task<T>> getItemCallback, object dependsOn, TimeSpan duration,
            bool dataChanged = false,
            bool traceLog = false)
            where T : class, new()
        {
        //    return await GetAsync(getItemCallback, dependsOn, duration, new CancellationToken(), dataChanged, traceLog);
        //}

        //public async Task<T> GetAsync<T>(Func<Task<T>> getItemCallback, object dependsOn, TimeSpan duration,
        //    CancellationToken ct,
        //    bool dataChanged = false,
        //    bool traceLog = false)
        //    where T : class, new()
        //{
            //http://stackoverflow.com/questions/31831860/async-threadsafe-get-from-memorycache
            var cacheKey = GetCacheKey(getItemCallback, dependsOn);
            if (traceLog)
            {
                var debug = _cache.Get(cacheKey) as T;
                Logger.Debug($"Mem:GetAsync: {cacheKey},datachange: {dataChanged}, depend:{dependsOn.ToJson()} {debug?.ToJson()}");
            }

            var item = (dataChanged) ? null : _cache.Get(cacheKey) as T;

            if (item == null)
            {
                if (traceLog)
                {
                    Logger.Debug($"GetAsync: {cacheKey},call function waitAsync");
                }
                await semaphoreSlim.WaitAsync();
                try
                {
                    if (traceLog)
                    {
                        Logger.Debug($"GetAsync: {cacheKey},await callback");
                    }
                    item = await getItemCallback();
                    if (item != null)
                    {
                        if (traceLog)
                        {
                            Logger.Debug($"GetAsync: {cacheKey},cache until {DateTime.Now.Add(duration).ToString("HH:mm:ss")}");
                        }
                        _cache.Add(cacheKey, item, DateTime.Now.Add(duration));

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
                            Logger.Debug($"GetAsync: {cacheKey}, return null.");
                        }
                    }
                   
                }
                finally
                {
                    semaphoreSlim.Release();
                }
            }
            return item;
        }

        public T GetOrSet<T>(Func<T> getItemCallback, object dependsOn, TimeSpan duration, bool dataChanged = false, bool traceLog = false)
            where T : class, new()
        {
            var cacheKey = GetCacheKey(getItemCallback, dependsOn);
            if (traceLog)
            {
                Logger.Debug($"Mem:GetOrSet: InMemory: {_cache.Select(k => k.Key).ToJson()}");
                var debug = _cache.Get(cacheKey) as T;
                Logger.Debug($"Mem:GetOrSet: {cacheKey},datachange: {dataChanged}, depend:{dependsOn.ToJson()} {debug?.ToJson()}");
            }

            var item = (dataChanged) ? null : _cache.Get(cacheKey) as T;

            if (item == null)
            {
                if (traceLog)
                {
                    Logger.Debug($"GetOrSet: {cacheKey},call function");
                }
                lock (CacheLockObject)
                {
                    item = getItemCallback();
                    if (item.IsNotNull())
                    {
                        if (traceLog)
                        {
                            Logger.Debug($"GetOrSet: Add: {cacheKey}, until {DateTime.Now.Add(duration)}");
                        }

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
                    }
                }
            }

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

        private string GetCacheKey<T>(Func<T> itemCallback, object dependsOn) where T : class
        {
            var methodType = itemCallback.GetType();
            return (methodType.FullName + dependsOn.ToJson()).HashSha1();
        }
    }
}