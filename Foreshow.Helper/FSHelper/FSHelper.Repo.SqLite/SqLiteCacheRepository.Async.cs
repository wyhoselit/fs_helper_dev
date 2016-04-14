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
    using Foreshow.Helper.Model;
    using Foreshow.Helper.Windows;

    using FSHelper.Repo.SqLite.Model;
    using System.Linq.Expressions;

    #endregion

    public partial class SqLiteCacheRepository
    {
        private SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1);
        private List<string> runningFuncAsync = new List<string>();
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
                if (runningFuncAsync.Exists(w => w == cacheKey))
                {
                    Logger.Debug("Function " + cacheKey + " already running. Return last val.");
                    item = await GetLastCacheDataAsync<T>(cacheKey);
                }
                else
                {
                    runningFuncAsync.Add(cacheKey);
                    await semaphoreSlim.WaitAsync();
                    try
                    {
                        item = await getItemCallback();
                        if (item != null)
                        {
                            await SaveDbCacheHistoryKeyAsync(cacheKey, item, duration);
                        }
                        else
                        {
                            Logger.Warn("Canot get Data. Return Last Cache.");
                            item = await GetLastCacheDataAsync<T>(cacheKey);
                        }
                    }
                    finally
                    {
                        runningFuncAsync.Remove(cacheKey);
                        semaphoreSlim.Release();
                    }
                }
                
            }
            return item;
        }

        private async Task<OperationStatus> SaveDbCacheHistoryKeyAsync<T>(string cacheKey, T cacheObj, TimeSpan duration)
            where T : class, new()
        {
            var optStatus = new OperationStatus { Status = true };
            try
            {
                if (duration.TotalSeconds <= 0)
                {
                    Logger.Warn("No Duration We dont save data. " + duration.TotalSeconds);
                    optStatus.Message = "No need to save because of duration 0 s.";
                    return optStatus;
                }
                var cacheObject = cacheObj.ToCacheHistory(cacheKey, duration);

                DataContext.CacheHistory.Add(cacheObject);
                await DataContext.SaveChangesAsync();

                await CacheHistoryDbCleanAsync(cacheKey);

                Logger.Debug(
                    "SaveDbCacheHistoryKey: Cached " + cacheObject.DataType + " until: " + cacheObject.CacheToDateTime);

                return optStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveDbCacheHistoryKeyAsync Error".Add(exp.Message, _configuration.ToJsonNullIgnore()));
                return OperationStatus.CreateFromException("Cannot save cache History".Add(exp.Message), exp);
            }
        }

        public async Task<OperationStatus> CacheHistoryDbCleanAsync(string dataType)
        {
            try
            {
                var unixTime = DateTime.Now.DateTimeToUnixTimestamp();

                return await this.DeleteCacheHistoriesAsync(
                    r => 
                        r.DataType == dataType 
                        && r.CacheToUnixTime < unixTime);
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("Cannot CacheHistoryDbCleanAsync ".Add(exp.Message), exp);
            }
        }
        public async Task<OperationStatus> DeleteCacheHistoriesAsync(Expression<Func<CacheHistory, bool>> predicate)
        {
            var optStatus = new OperationStatus { Status = true };
            try
            {
                if (predicate == null)
                {
                    optStatus.Message = "this will remove all. give some expression";
                    return optStatus;
                }

                var query = DataContext.CacheHistory.Where(predicate);

                // Logger.Debug("DeleteCache Histories Query".Add(
                // query.ToString()
                // ));
                var records = await query.ToListAsync();

                if (records.Any())
                {
                    optStatus.Message = "DeleteCacheHistoriesAsync Will Delete # " + records.Count;

                    DataContext.CacheHistory.RemoveRange(records);
                    await DataContext.SaveChangesAsync();

                    // http://stackoverflow.com/questions/31127676/vacuum-sqlite-database-with-entityframework-6-1
                    //todo: tolong
                    //DataContext.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, "VACUUM;");
                    Logger.Debug("DeleteCacheHistoriesAsync Deleted #" + records.Count);
                }

                return optStatus;
            }
            catch (Exception exp)
            {
                Logger.Error(this.GetType().FullName + " Delete Error.".Add(exp.Message), exp);
                return OperationStatus.CreateFromException("DeleteCacheHistories error.".Add(exp.Message), exp);
            }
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