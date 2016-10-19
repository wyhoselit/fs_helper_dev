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
        private readonly MemoryCache _cache = MemoryCache.Default;
        private readonly SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1);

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
            bool dataChanged = false)
            where T : class, new()
        {
            //http://stackoverflow.com/questions/31831860/async-threadsafe-get-from-memorycache
            var cacheKey = GetCacheKey(getItemCallback, dependsOn);

            var item = (dataChanged) ? null : _cache.Get(cacheKey) as T;

            if (item == null)
            {
                await semaphoreSlim.WaitAsync();
                try
                {
                    item = await getItemCallback();
                    if (item != null)
                    {
                        _cache.Add(cacheKey, item, DateTime.Now.Add(duration));

                        //Logger.DebugFormat("GetAsync: # of {0} : {1}/{2}", 
                        //    cacheKey, 
                        //    _cache.Count(w => w.Key.Equals(cacheKey)),
                        //    _cache.Count()
                        //    );
                    }
                }
                finally
                {
                    semaphoreSlim.Release();
                }
            }
            return item;
        }

        public T GetOrSet<T>(Func<T> getItemCallback, object dependsOn, TimeSpan duration, bool dataChanged = false)
            where T : class, new()
        {
            var cacheKey = GetCacheKey(getItemCallback, dependsOn);

            var item = (dataChanged) ? null : _cache.Get(cacheKey) as T;
            if (item == null)
            {
                lock (CacheLockObject)
                {
                    item = getItemCallback();
                    if (item.IsNotNull())
                    {
                        _cache.Add(cacheKey, item, DateTime.Now.Add(duration));
                        //Logger.DebugFormat("GetOrSet datachanged: # of {0} : {1}/{2}",
                        //    cacheKey,
                        //    _cache.Count(w => w.Key.Equals(cacheKey)),
                        //    _cache.Count()
                        //    );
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