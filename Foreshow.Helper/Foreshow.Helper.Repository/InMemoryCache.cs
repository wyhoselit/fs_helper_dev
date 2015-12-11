namespace Foreshow.Helper.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Runtime.Caching;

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

        private static readonly object CacheLockObject = new object();

        private static string emptyObject = new object().ToJson();

        private static string emptyList = new List<object>().ToJson();

        public T GetOrSet<T>(Func<T> getItemCallback, object dependsOn, TimeSpan duration, bool dataChanged = false)
            where T : class, new()
        {
            string cacheKey = GetCacheKey(getItemCallback, dependsOn);

            T item = (dataChanged) ? null : MemoryCache.Default.Get(cacheKey) as T;
            if (item == null)
            {
                lock (CacheLockObject)
                {
                    item = getItemCallback();
                    if (item.IsNotNull() && item.ToJson() != emptyObject && item.ToJson() != emptyList)
                    {
                        MemoryCache.Default.Add(cacheKey, item, DateTime.Now.Add(duration));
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

        public T GetOrSet<T>(string cacheKey, Func<T> getItemCallback, TimeSpan duration) where T : class
        {
            T item = MemoryCache.Default.Get(cacheKey) as T;
            if (item == null)
            {
                item = getItemCallback();
                MemoryCache.Default.Add(cacheKey, item, DateTime.Now.Add(duration));
            }
            return item;
        }
    }
}