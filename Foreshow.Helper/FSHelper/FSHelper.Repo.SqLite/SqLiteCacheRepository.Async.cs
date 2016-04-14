namespace FSHelper.Repo.SqLite
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Windows;

    using FSHelper.Repo.SqLite.Model;

    #endregion

    public partial class SqLiteCacheRepository
    {
        private SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1);

        public async Task<T> GetAsync<T>(
            Func<Task<T>> getItemCallback,
            object dependsOn,
            TimeSpan duration,
            bool dataChanged = false) where T : class, new()
        {
            //http://stackoverflow.com/questions/31831860/async-threadsafe-get-from-memorycache
            string cacheKey = GetCacheKey(getItemCallback, dependsOn);

            T item = (dataChanged) ? null : await GetDbCacheDataAsync<T>(cacheKey) as T;

            if (item == null)
            {
                await semaphoreSlim.WaitAsync();
                try
                {
                    item = await getItemCallback();
                    if (item != null)
                    {
                        SaveDbCacheHistoryKey(cacheKey, item, duration);
                    }
                }
                finally
                {
                    semaphoreSlim.Release();
                }
            }
            return item;
        }

        public async Task<T> GetLastAsync<T>(Func<Task<T>> getItemCallback, object dependsOn) where T : class, new()
        {
            //http://stackoverflow.com/questions/31831860/async-threadsafe-get-from-memorycache
            string cacheKey = GetCacheKey(getItemCallback, dependsOn);

            await semaphoreSlim.WaitAsync();
            try
            {
                return await GetLastCacheDataAsync<T>(cacheKey);
            }
            finally
            {
                semaphoreSlim.Release();
            }
            return null;
        }

        private async Task<object> GetDbCacheDataAsync<T>(string cacheKey) where T : class, new()
        {
            try
            {
                var unixTime = DateTime.Now.DateTimeToUnixTimestamp();
                var allCache = await this.GetAllCacheHistoriesAsyncCache();

                var thisCache =
                    allCache.Where(t => t.DataType == cacheKey && t.CacheToUnixTime > unixTime)
                        .OrderByDescending(o => o.CacheToDateTime)
                        .FirstOrDefault();
                if (thisCache == null)
                {
                    return null;
                }

                Logger.Debug("Get Data From SQLite Repo.");
                //return thisCache.Data.FromJson<T>();
                return thisCache.DataCompress.GzipDecompressToString().FromJson<T>();
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<T> GetLastCacheDataAsync<T>(string cacheKey) where T : class, new()
        {
            try
            {
                var query = await this.GetAllCacheHistoriesAsync();

                var lastCache =
                    query.Where(t => t.DataType == cacheKey).OrderByDescending(r => r.CacheToDateTime).FirstOrDefault();
                if (lastCache == null)
                {
                    return null;
                }

                //return lastCache.Data.FromJson<T>();
                return lastCache.DataCompress.GzipDecompressToString().FromJson<T>();
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<List<CacheHistory>> GetAllCacheHistoriesAsync()
        {
            Logger.Debug(this.GetType().FullName + " SQLite Config".Add(_configuration.ToJsonNullIgnore()));

            Logger.Debug(_configuration.DbPath + " = " + _configuration.DbPath.GetFileSize().ToDisplayNumber("b"));

            var cacheList = await DataContext.CacheHistory.ToListAsync();
            Logger.Debug("# of Cache: " + cacheList.Count);
            return cacheList;
        }

        public async Task<List<CacheHistory>> GetAllCacheHistoriesAsyncCache()
        {
            return
                await
                _cacheData.GetAsync(
                    () => { return GetAllCacheHistoriesAsync(); },
                    _configuration.DbPath + this.GetType().FullName,
                    _configuration.CacheMemoryTimeSpan);
        }
    }
}