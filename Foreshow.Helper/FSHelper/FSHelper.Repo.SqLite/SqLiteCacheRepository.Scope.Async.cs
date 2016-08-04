using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FSHelper.Repo.SqLite.Model;

namespace FSHelper.Repo.SqLite
{
    public partial class SqLiteCacheRepository
    {
        private readonly List<string> _runningFuncScopeAsync = new List<string>();
        private readonly SemaphoreSlim _semaphoreSlimScope = new SemaphoreSlim(1);
        private List<CacheHistory> _cacheHistoriesScope;

        public async Task<T> GetScopeAsync<T>(
            Func<Task<T>> getItemCallback,
            object dependsOn,
            TimeSpan duration,
            bool dataChanged = false) where T : class, new()
        {
            //http://stackoverflow.com/questions/31831860/async-threadsafe-get-from-memorycache
            var cacheKey = GetCacheKey(getItemCallback, dependsOn);

            var item = (dataChanged) ? null : await GetDbCacheDataScopeAsync<T>(cacheKey) as T;

            if (item == null)
            {
                var lastItem = await GetLastCacheDataScopeAsync<T>(cacheKey);

                if (_runningFuncScopeAsync.Exists(w => w == cacheKey))
                {
                    Logger.Debug("Function " + cacheKey + " already running. Return last val.");
                    item = lastItem;
                }
                else
                {
                    _runningFuncScopeAsync.Add(cacheKey);
                    await _semaphoreSlimScope.WaitAsync();
                    try
                    {
                        item = await getItemCallback();
                        if (item != null)
                        {
                            await SaveDbCacheHistoryKeyScopeAsync(cacheKey, item, duration);
                        }
                        else
                        {
                            Logger.Warn("GetScopeAsync: Canot get Data. Return Last Cache using scope.");
                            item = lastItem;
                        }
                    }
                    finally
                    {
                        _runningFuncScopeAsync.Remove(cacheKey);
                        _semaphoreSlimScope.Release();
                    }
                }
            }
            return item;
        }

        private async Task<OperationStatus> SaveDbCacheHistoryKeyScopeAsync<T>(string cacheKey, T cacheObj,
            TimeSpan duration)
            where T : class, new()
        {
            var optStatus = new OperationStatus {Status = true};
            try
            {
                if (duration.TotalSeconds <= 0)
                {
                    Logger.Warn("SaveDbCacheHistoryKeyScopeAsync: No Duration We dont save data. " +
                                duration.TotalSeconds);
                    optStatus.Message = "No need to save because of duration 0 s.";
                    return optStatus;
                }

                using (var dbContextScope = _configuration.DbContextScopeFactory.Create())
                {
                    var dbContext = dbContextScope.DbContexts.Get<SqLiteCacheDbContext>();

                    var cacheObject = cacheObj.ToCacheHistory(cacheKey, duration);

                    dbContext.CacheHistory.Add(cacheObject);


                    await CacheHistoryDbCleanScopeAsync(cacheKey);

                    Logger.DebugFormat("SaveDbCacheHistoryKeyScopeAsync: id: {0} Cached {1}, until: {2} @{3}",
                        cacheKey,
                        cacheObj.GetType().FullName,
                        cacheObject.CacheToDateTime,
                        DataContext.Database.Connection.ConnectionString);

                   optStatus.RecordsAffected =  await SaveDbCacheAsync();
                }


                return optStatus;
            }
            catch (Exception exp)
            {
                Logger.Error(
                    "SaveDbCacheHistoryKeyScopeAsync: Error".Add(exp.Message, _configuration.ToJsonNullIgnore()), exp);
                return OperationStatus.CreateFromException("Cannot save cache History".Add(exp.Message), exp);
            }
        }

        public async Task<OperationStatus> CacheHistoryDbCleanScopeAsync(string dataType)
        {
            try
            {
                var unixTime = DateTime.Now.AddSeconds(-1).DateTimeToUnixTimestamp();

                return await DeleteCacheHistoriesScopeAsync(
                    r =>
                        r.DataType == dataType
                        && r.CacheToUnixTime < unixTime);

            }
            catch (Exception exp)
            {
                Logger.Error("CacheHistoryDbCleanScopeAsync: error", exp);
                return OperationStatus.CreateFromException("Cannot CacheHistoryDbCleanAsync ".Add(exp.Message), exp);
            }
        }

        public async Task<OperationStatus> DeleteCacheHistoriesScopeAsync(Expression<Func<CacheHistory, bool>> predicate)
        {
            var optStatus = new OperationStatus {Status = true};
            try
            {
                if (predicate == null)
                {
                    optStatus.Message = "this will remove all. give some expression";
                    return optStatus;
                }
                using (var dbContextScope = _configuration.DbContextScopeFactory.Create())
                {
                    var dbContext = dbContextScope.DbContexts.Get<SqLiteCacheDbContext>();

                    var query = dbContext.CacheHistory.Where(predicate);

                    // Logger.Debug("DeleteCache Histories Query".Add(
                    // query.ToString()
                    // ));
                    var records = await query.ToListAsync();

                    if (records.Any())
                    {
                        optStatus.Message = "DeleteCacheHistoriesScopeAsync Will Delete # " + records.Count;

                        dbContext.CacheHistory.RemoveRange(records);

                        // http://stackoverflow.com/questions/31127676/vacuum-sqlite-database-with-entityframework-6-1
                        //todo: tolong
                        //DataContext.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, "VACUUM;");
                        Logger.Debug("DeleteCacheHistoriesScopeAsync Deleted #" + records.Count);
                    }

                    await dbContextScope.SaveChangesAsync();

                    return optStatus;
                }
            }
            catch (Exception exp)
            {
                Logger.Error("DeleteCacheHistoriesScopeAsync:  Delete Error.", exp);
                return OperationStatus.CreateFromException("DeleteCacheHistoriesScopeAsync error.".Add(exp.Message), exp);
            }
        }

        private async Task<object> GetDbCacheDataScopeAsync<T>(string cacheKey) where T : class, new()
        {
            try
            {
                var unixTime = DateTime.Now.DateTimeToUnixTimestamp();
                var allCache = await GetAllCacheHistoriesScopeAsync();

                var thisCache =
                    allCache.Where(t => t.DataType == cacheKey && t.CacheToUnixTime >= unixTime)
                        .OrderByDescending(o => o.CacheToDateTime)
                        .FirstOrDefault();
                if (thisCache == null) return null;

                Logger.Debug("Get Data From GetDbCacheDataScopeAsync:" + cacheKey);
                //return thisCache.Data.FromJson<T>();
                return
                    typeof (T).GetType().IsSerializable
                        ? thisCache?.DataCompress.FromSerializer<T>()
                        : thisCache?.DataCompress.GzipDecompressToString().FromJson<T>();
            }
            catch (Exception exp)
            {
                Logger.Error("GetDbCacheDataScopeAsync: Error id: " + cacheKey, exp);
                return null;
            }
        }

        public async Task<T> GetLastScopeAsync<T>(Func<Task<T>> getItemCallback, object dependsOn, TimeSpan duration)
            where T : class, new()
        {
            //http://stackoverflow.com/questions/31831860/async-threadsafe-get-from-memorycache
            var cacheKey = GetCacheKey(getItemCallback, dependsOn);

            try
            {
                var lastData = await GetLastCacheDataScopeAsync<T>(cacheKey);
                if (lastData != null)
                {
                    return lastData;
                }
                return await GetScopeAsync(getItemCallback, dependsOn, duration);
            }
            catch (Exception exp)
            {
                Logger.Error("GetLastScopeAsync: error id " + cacheKey, exp);
            }
            return null;
        }

        private async Task<T> GetLastCacheDataScopeAsync<T>(string cacheKey) where T : class, new()
        {
            try
            {
                var query = await GetAllCacheHistoriesScopeAsync();

                var lastCache =
                    query.Where(t => t.DataType == cacheKey).OrderByDescending(r => r.CacheToDateTime).FirstOrDefault();
                if (lastCache == null)
                {
                    Logger.WarnFormat("GetLastCacheDataScopeAsync: id{0} is null", cacheKey);
                    return null;
                }
                return
                    typeof (T).GetType().IsSerializable
                        ? lastCache?.DataCompress.FromSerializer<T>()
                        : lastCache?.DataCompress.GzipDecompressToString().FromJson<T>();
            }
            catch (Exception exp)
            {
                Logger.Error("GetLastCacheDataScopeAsync: Error id: " + cacheKey, exp);
                return null;
            }
        }

        public async Task<List<CacheHistory>> GetAllCacheHistoriesScopeAsync()
        {
            try
            {
                using (var dbContextScope = _configuration.DbContextScopeFactory.CreateReadOnly())
                {
                    var dbContext = dbContextScope.DbContexts.Get<SqLiteCacheDbContext>();

                    var cacheList = await dbContext.CacheHistory.ToListAsync();
                    _cacheHistoriesScope = cacheList;
                    return cacheList;
                }
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllCacheHistoriesScopeAsync: Error", exp);
                return _cacheHistoriesScope;
            }
        }
    }
}