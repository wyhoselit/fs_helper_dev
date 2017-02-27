using System;
using System.Collections.Generic;
using System.Data;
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

    #region

    #endregion

    public partial class SqLiteCacheRepository
    {
        private readonly List<string> runningFuncAsync = new List<string>();
        private readonly SemaphoreSlim saveSemaphoreSlim = new SemaphoreSlim(1);
        private readonly SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1);
        private List<CacheHistory> _cacheHistories;


        public async Task<T> GetAsync<T>(
            Func<Task<T>> getItemCallback,
            object dependsOn,
            TimeSpan duration,
            bool dataChanged = false) where T : class, new()
        {
            return await GetAsync(getItemCallback, dependsOn, duration, new CancellationToken(), dataChanged);
        }
        public async Task<T> GetAsync<T>(
            Func<Task<T>> getItemCallback,
            object dependsOn,
            TimeSpan duration,
            CancellationToken ct,
            bool dataChanged = false) where T : class, new()
        {
            //http://stackoverflow.com/questions/31831860/async-threadsafe-get-from-memorycache
            var cacheKey = GetCacheKey(getItemCallback, dependsOn);
            var item = (dataChanged) ? null : await GetDbCacheDataAsync<T>(cacheKey,ct) as T;
            ct.ThrowIfCancellationRequested();
            if (item == null)
            {
                var lastItem = await GetLastCacheDataAsync<T>(cacheKey);
                if (runningFuncAsync.Exists(w => w == cacheKey))
                {
                    Logger.Debug("Function " + cacheKey + " already running. Return last val.");
                    item = lastItem;
                }
                else
                {
                    await semaphoreSlim.WaitAsync(ct);
                    lock (runningFuncAsync)
                    {
                        runningFuncAsync.Add(cacheKey);
                    }
                    try
                    {
                        item = await getItemCallback();
                        if (item != null)
                        {
                            await SaveDbCacheHistoryKeyAsync(cacheKey, item, duration);
                        }
                        else
                        {
                            Logger.Warn("GetAsync: Canot get Data. Return Last Cache.");
                            item = lastItem;
                        }
                    }
                    finally
                    {
                        lock (runningFuncAsync)
                        {
                            runningFuncAsync.Remove(cacheKey);
                        }
                        semaphoreSlim.Release();
                    }
                }
            }
            return item;
        }
        public async Task<T> GetLastAsync<T>(Func<Task<T>> getItemCallback, object dependsOn, TimeSpan duration)
            where T : class, new()
        {
            return await GetLastAsync(getItemCallback, dependsOn, duration, new CancellationToken());
        }
        public async Task<T> GetLastAsync<T>(Func<Task<T>> getItemCallback, object dependsOn, TimeSpan duration,CancellationToken ct)
            where T : class, new()
        {
            //http://stackoverflow.com/questions/31831860/async-threadsafe-get-from-memorycache
            var cacheKey = GetCacheKey(getItemCallback, dependsOn);
            try
            {
                var lastData = await GetLastCacheDataAsync<T>(cacheKey,ct);
                ct.ThrowIfCancellationRequested();
                if (lastData != null)
                {
                    return lastData;
                }

                return await GetAsync(getItemCallback, dependsOn, duration,ct);
            }
            catch (Exception exp)
            {
                Logger.Error("GetLastAsync: error id " + cacheKey, exp);
            }
            return null;
        }

        public async Task<List<CacheHistory>> GetAllCacheHistoriesAsync()
        {
            return await GetAllCacheHistoriesAsync(new CancellationToken());
        }
        public async Task<List<CacheHistory>> GetAllCacheHistoriesAsync(CancellationToken ct)
        {
            try
            {
                lock (runningFuncAsync)
                {
                    if (runningFuncAsync.Exists(w => w == "GetAllCacheHistoriesAsync"))
                    {
                        if (_cacheHistories.IsNotNull() && _cacheHistories.Any())
                        {
                            Logger.Debug("GetAllCacheHistoriesAsync is running. return last");
                            return _cacheHistories;
                        }
                        else
                        {
                            Logger.DebugFormat("GetAllCacheHistoriesAsync is running. But Histories is no data?{0}",
                                _cacheHistories?.Count);
                        }
                    }
                
                    runningFuncAsync.Add("GetAllCacheHistoriesAsync");
                }
                //Logger.Debug(GetType().FullName + " SQLite Config".Add(_configuration.ToJsonNullIgnore()));

                //Logger.Debug(_configuration.DbPath + " = " + _configuration.DbPath.GetFileSize().ToDisplayNumber("b"));

                if (DataContext.Database.Connection.State.HasFlag(ConnectionState.Open))
                {
                    _cacheHistories = await DataContext.CacheHistory.ToListAsync(ct);
                    //Logger.Debug("# of Cache: " + cacheList.Count);
                    _cacheData.CleanCache();
                }
                ct.ThrowIfCancellationRequested();

                return _cacheHistories;
            }
            catch (Exception exp)
            {
                //todo: known bugs
//                [2016-08-04 15:17:12,842]
//        [3](:0) [ERROR]
//        FSHelper.Repo.SqLite.SqLiteCacheRepository - GetAllCacheHistoriesAsync: error
//System.NotSupportedException: A second operation started on this context before a previous asynchronous operation completed.Use 'await' to ensure that any asynchronous operations have completed before calling another method on this context.Any instance members are not guaranteed to be thread safe.
//   ©ó System.Data.Entity.Internal.ThrowingMonitor.EnsureNotEntered()
//   ©ó System.Data.Entity.Core.Objects.ObjectQuery`1.System.Data.Entity.Infrastructure.IDbAsyncEnumerable<T>.GetAsyncEnumerator()
//   ©ó System.Data.Entity.Infrastructure.IDbAsyncEnumerableExtensions.ForEachAsync[T](IDbAsyncEnumerable`1 source, Action`1 action, CancellationToken cancellationToken)
//   ©ó System.Data.Entity.Infrastructure.IDbAsyncEnumerableExtensions.ToListAsync[T](IDbAsyncEnumerable`1 source, CancellationToken cancellationToken)
//   ©ó System.Data.Entity.Infrastructure.IDbAsyncEnumerableExtensions.ToListAsync[T](IDbAsyncEnumerable`1 source)
//   ©ó FSHelper.Repo.SqLite.SqLiteCacheRepository.<GetAllCacheHistoriesAsync>d__6.MoveNext()

                //             System.NotSupportedException: A second operation started on this context before a previous asynchronous operation completed.Use 'await' to ensure that any asynchronous operations have completed before calling another method on this context.Any instance members are not guaranteed to be thread safe.
                //於 System.Data.Entity.Internal.ThrowingMonitor.EnsureNotEntered()
                //             System.ArgumentException: 已經加入含有相同索引鍵的項目。
                //於 System.ThrowHelper.ThrowArgumentException(ExceptionResource resource)
                //於 System.Collections.Generic.Dictionary`2.Insert(TKey key, TValue value, Boolean add)

                Logger.Error("GetAllCacheHistoriesAsync: error", exp);
                return _cacheHistories;
            }
            finally
            {
                lock (runningFuncAsync)
                {
                    runningFuncAsync.Remove("GetAllCacheHistoriesAsync");
                }
            }
        }
        public async Task<List<CacheHistory>> GetAllCacheHistoriesAsyncCache()
        {
            return await GetAllCacheHistoriesAsyncCache(new CancellationToken());
        }
        public async Task<List<CacheHistory>> GetAllCacheHistoriesAsyncCache(CancellationToken ct)
        {
            return
                await
                    _cacheData.GetAsync(
                        async () => { return await GetAllCacheHistoriesAsync(ct); },
                        _configuration.DbPath + GetType().FullName,
                        _configuration.CacheMemoryTimeSpan);
        }
        public async Task<int> SaveDbCacheAsync()
        {
            return await SaveDbCacheAsync(new CancellationToken());
        }
        public async Task<int> SaveDbCacheAsync(CancellationToken ct)
        {
            try
            {
                await saveSemaphoreSlim.WaitAsync(ct);
                //update _cacheHistories;
                _cacheHistories = await DataContext.CacheHistory.ToListAsync(ct);
                ct.ThrowIfCancellationRequested();
                var saved = await DataContext.SaveChangesAsync(ct);
                Logger.DebugFormat("SaveDbCacheAsync: # {0} saved. @ {1} ", saved,
                    DataContext.Database.Connection.ConnectionString);
                return saved;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveDbCacheAsync:  Error ".Add(exp.Message, _configuration.ToJsonNullIgnore()),
                    exp);
                return 0;
            }
            finally
            {
                saveSemaphoreSlim.Release();
            }
        }

        private async Task<OperationStatus> SaveDbCacheHistoryKeyAsync<T>(string cacheKey, T cacheObj, TimeSpan duration)
            where T : class, new()
        {
            return await SaveDbCacheHistoryKeyAsync(cacheKey, cacheObj, duration, new CancellationToken());
        }
        private async Task<OperationStatus> SaveDbCacheHistoryKeyAsync<T>(string cacheKey, T cacheObj, TimeSpan duration, CancellationToken ct)
            where T : class, new()
        {
            var optStatus = new OperationStatus {Status = true};
            try
            {
                if (duration.TotalSeconds <= 0)
                {
                    Logger.Warn("SaveDbCacheHistoryKeyAsync: No Duration We dont save data. " + duration.TotalSeconds);
                    optStatus.Message = "No need to save because of duration 0 s.";
                    return optStatus;
                }
                var cacheObject = cacheObj.ToCacheHistory(cacheKey, duration);

                DataContext.CacheHistory.Add(cacheObject);

                await CacheHistoryDbCleanAsync(cacheKey,ct);

                _cacheHistories = await DataContext.CacheHistory.ToListAsync(ct);
                ct.ThrowIfCancellationRequested();
                Logger.DebugFormat("SaveDbCacheHistoryKeyAsync: id: {0} Cached {1}, until: {2} @{3}",
                    cacheKey,
                    cacheObj.GetType().FullName,
                    cacheObject.CacheToDateTime,
                    DataContext.Database.Connection.ConnectionString);


                optStatus.RecordsAffected = await SaveDbCacheAsync(ct);
                return optStatus;
            }
            catch (Exception exp)
            {
                //todo: known bugs
                //                A second operation started on this context before a previous asynchronous operation completed.Use 'await' to ensure that any asynchronous operations have completed before calling another method on this context.Any instance members are not guaranteed to be thread safe.
                //{ "cacheMemoryTimeSpan":"00:00:05","cacheDbTimeSpan":"00:20:00","dbContextScopeFactory":{ },"ambientDbContextLocator":{ },"dbPath":"C:\\Windows\\TEMP\\.Cache\\Scom-10.2.10.20-OperationsManagerTPOMCN.db"}

                //                System.NotSupportedException: A second operation started on this context before a previous asynchronous operation completed.Use 'await' to ensure that any asynchronous operations have completed before calling another method on this context.Any instance members are not guaranteed to be thread safe.
                //   於 System.Data.Entity.Internal.ThrowingMonitor.EnsureNotEntered()
                //The changes to the database were committed successfully, but an error occurred while updating the object context. The ObjectContext might be in an inconsistent state.Inner exception message: Saving or accepting changes failed because more than one entity of type 'FSHelper.Repo.SqLite.Model.CacheHistory' have the same primary key value. Ensure that explicitly set primary key values are unique.Ensure that database - generated primary keys are configured correctly in the database and in the Entity Framework model. Use the Entity Designer for Database First/ Model First configuration.Use the 'HasDatabaseGeneratedOption" fluent API or 'DatabaseGeneratedAttribute' for Code First configuration.
                //             System.InvalidOperationException: The changes to the database were committed successfully, but an error occurred while updating the object context. The ObjectContext might be in an inconsistent state.Inner exception message: Saving or accepting changes failed because more than one entity of type 'FSHelper.Repo.SqLite.Model.CacheHistory' have the same primary key value. Ensure that explicitly set primary key values are unique.Ensure that database - generated primary keys are configured correctly in the database and in the Entity Framework model. Use the Entity Designer for Database First/ Model First configuration.Use the 'HasDatabaseGeneratedOption" fluent API or 'DatabaseGeneratedAttribute' for Code First configuration. ---> System.InvalidOperationException: Saving or accepting changes failed because more than one entity of type 'FSHelper.Repo.SqLite.Model.CacheHistory' have the same primary key value. Ensure that explicitly set primary key values are unique. Ensure that database-generated primary keys are configured correctly in the database and in the Entity Framework model. Use the Entity Designer for Database First/Model First configuration. Use the 'HasDatabaseGeneratedOption" fluent API or 'DatabaseGeneratedAttribute' for Code First configuration.
                //於 System.Data.Entity.Core.Objects.ObjectStateManager.FixupKey(EntityEntry entry)
                //_configuration is not current config?
                Logger.Error("SaveDbCacheHistoryKeyAsync:  Error ".Add(exp.Message, _configuration.ToJsonNullIgnore()),
                    exp);

                return OperationStatus.CreateFromException("Cannot save cache History".Add(exp.Message), exp);
            }
        }
        public async Task<OperationStatus> CacheHistoryDbCleanAsync(string dataType)
        {
            return await CacheHistoryDbCleanAsync(dataType, new CancellationToken());
        }
        public async Task<OperationStatus> CacheHistoryDbCleanAsync(string dataType, CancellationToken ct)
        {
            try
            {
                var unixTime = DateTime.Now.AddSeconds(-1).DateTimeToUnixTimestamp();

                var result = await DeleteCacheHistoriesAsync(
                    r =>
                        r.DataType == dataType
                        && r.CacheToUnixTime < unixTime, ct);
                ct.ThrowIfCancellationRequested();
                return result;
            }
            catch (Exception exp)
            {
                Logger.Error("CacheHistoryDbCleanAsync: error", exp);
                return OperationStatus.CreateFromException("Cannot CacheHistoryDbCleanAsync ".Add(exp.Message), exp);
            }
        }
        public async Task<OperationStatus> DeleteCacheHistoriesAsync(Expression<Func<CacheHistory, bool>> predicate)
        {
            return await DeleteCacheHistoriesAsync(predicate, new CancellationToken());
        }
        public async Task<OperationStatus> DeleteCacheHistoriesAsync(Expression<Func<CacheHistory, bool>> predicate, CancellationToken ct)
        {
            var optStatus = new OperationStatus {Status = true};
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
                var records = await query.ToListAsync(ct);
                ct.ThrowIfCancellationRequested();
                if (records.Any())
                {
                    optStatus.Message = "DeleteCacheHistoriesAsync Will Delete # " + records.Count;

                    DataContext.CacheHistory.RemoveRange(records);
                    //save @ SaveDbCacheHistoryKeyAsync
                    //await DataContext.SaveChangesAsync();

                    // http://stackoverflow.com/questions/31127676/vacuum-sqlite-database-with-entityframework-6-1
                    //todo: tolong
                    //DataContext.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, "VACUUM;");
                    Logger.Debug("DeleteCacheHistoriesAsync Deleted #" + records.Count);
                }

                return optStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("DeleteCacheHistoriesAsync: Error.", exp);
                return OperationStatus.CreateFromException("DeleteCacheHistories error.".Add(exp.Message), exp);
            }
        }

        private async Task<object> GetDbCacheDataAsync<T>(string cacheKey, CancellationToken ct) where T : class, new()
        {
            try
            {
                var unixTime = DateTime.Now.DateTimeToUnixTimestamp();
                var allCache = await GetAllCacheHistoriesAsync(ct);
                ct.ThrowIfCancellationRequested();
                var thisCache =
                    allCache.Where(t => t.DataType == cacheKey && t.CacheToUnixTime >= unixTime)
                        .OrderByDescending(o => o.CacheToDateTime)
                        .FirstOrDefault();
                if (thisCache == null)
                {
                    //Logger.WarnFormat("GetDbCacheDataAsync: id:{0} cache is null.",cacheKey);
                    return null;
                }

                Logger.Debug("Get Data From GetDbCacheDataAsync: : " + cacheKey);
                //return thisCache.Data.FromJson<T>();
                return
                    typeof (T).IsSerializable
                        ? thisCache.DataCompress.FromSerializer<T>()
                        : thisCache.DataCompress.GzipDecompressToString().FromJson<T>();
            }
            catch (Exception exp)
            {
                Logger.Error("GetDbCacheDataAsync: Error id: " + cacheKey, exp);
                return null;
            }
        }
        public async Task<T> GetLastCacheDataAsync<T>(string cacheKey) where T : class, new()
        {
            return await GetLastCacheDataAsync<T>(cacheKey, new CancellationToken());
        }
        public async Task<T> GetLastCacheDataAsync<T>(string cacheKey, CancellationToken ct) where T : class, new()
        {
            try
            {
                var query = new List<CacheHistory>();
                if (_cacheHistories.IsNotNull() && _cacheHistories.Any())
                {
                    query = _cacheHistories;
                }
                else
                {
                    query = await GetAllCacheHistoriesAsync(ct);
                }
                ct.ThrowIfCancellationRequested();
                var lastCache =
                    query.Where(t => t.DataType == cacheKey).OrderByDescending(r => r.CacheToDateTime).FirstOrDefault();
                if (lastCache == null)
                {
                    Logger.WarnFormat("GetLastCacheDataAsync: id {0} is null", cacheKey);
                    return null;
                }

                //return lastCache.Data.FromJson<T>();
                return
                    typeof (T).IsSerializable
                        ? lastCache.DataCompress.FromSerializer<T>()
                        : lastCache.DataCompress.GzipDecompressToString().FromJson<T>();
            }
            catch (Exception exp)
            {
                Logger.Error("GetLastCacheDataAsync: Error id: " + cacheKey, exp);
                return null;
            }
        }
    }
}