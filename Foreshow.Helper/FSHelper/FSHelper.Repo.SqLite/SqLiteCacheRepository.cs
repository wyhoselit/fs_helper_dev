// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SqlLiteCacheRepository.cs" company="">
//   
// </copyright>
// <summary>
//   The sql lite cache repository.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FSHelper.Repo.SqLite.Model;

namespace FSHelper.Repo.SqLite
{

    #region

    #endregion

    /// <summary>
    ///     The sql lite cache repository.
    /// </summary>
    public partial class SqLiteCacheRepository
    {
        /// <summary>
        ///     The cache lock object.
        /// </summary>
        private readonly object CacheLockObject = new object();

        private readonly object SaveLock = new object();
        private readonly List<string> currentFunc = new List<string>();

        /// <summary>
        ///     The get or set.
        /// </summary>
        /// <param name="getItemCallBack">
        ///     The get item call back.
        /// </param>
        /// <param name="dependsOn">
        ///     The depends on.
        /// </param>
        /// <param name="duration">
        ///     The duration.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        ///     The <see cref="T" />.
        /// </returns>
        public T GetOrSet<T>(Func<T> getItemCallBack, object dependsOn, TimeSpan duration, bool isDataChanged = false)
            where T : class, new()
        {
            var cacheKey = GetCacheKey(getItemCallBack, dependsOn);
            var item = (isDataChanged) ? null : GetDbCacheData<T>(cacheKey);
            if (item == null)
            {
                if (currentFunc.Exists(w => w == cacheKey))
                {
                    Logger.Debug("Function " + cacheKey + " already running. Return last val.");

                    item = GetLastCacheData<T>(cacheKey);
                }
                else
                {
                    lock (currentFunc)
                    {
                        currentFunc.Add(cacheKey);
                    }

                    lock (CacheLockObject)
                    {
                        try
                        {
                            item = getItemCallBack();

                            if (item.IsNotNull())
                            {
                                SaveDbCacheHistoryKey(cacheKey, item, duration);
                            }
                            else
                            {
                                Logger.Warn("Canot get Data. Return Last Cache.");
                                item = GetLastCacheData<T>(cacheKey);
                            }
                        }
                        finally
                        {
                            lock (currentFunc)
                            {
                                currentFunc.Remove(cacheKey);
                            }
                        }
                    }
                }
            }

            return item;
        }

        public T GetLast<T>(Func<T> getItemCallBack, object dependsOn) where T : class, new()
        {
            var cacheKey = GetCacheKey(getItemCallBack, dependsOn);

            return GetLastCacheData<T>(cacheKey);
        }

        /// <summary>
        ///     The save cache history.
        /// </summary>
        /// <param name="cacheObj">
        ///     The cache obj.
        /// </param>
        /// <returns>
        ///     The <see cref="OperationStatus" />.
        /// </returns>
        public OperationStatus SaveCacheHistory(object cacheObj)
        {
            var optStatus = new OperationStatus {Status = true};
            try
            {
                var cacheObject = cacheObj.ToCacheHistory(cacheObj.GetType().FullName, _configuration.CacheDbTimeSpan);
                DataContext.CacheHistory.Add(cacheObject);
                CacheHistoryDbClean(cacheObject.GetType().Name);

                Logger.Debug(
                    "SaveCacheHistory: Saved Cache " + cacheObject.DataType + " in " + _configuration.DbPath +
                    " until: "
                    + cacheObject.CacheToDateTime);
                optStatus.RecordsAffected = SaveDbCache();
                return optStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveCacheHistory Error. ".Add(exp.Message), exp);
                return OperationStatus.CreateFromException("Cannot save cache History".Add(exp.Message), exp);
            }
        }

        /// <summary>
        ///     The get last cache data.
        /// </summary>
        /// <param name="cacheKey">
        ///     The cache key.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        ///     The <see cref="object" />.
        /// </returns>
        public T GetLastCacheData<T>(string cacheKey) where T : class, new()
        {
            try
            {
                var lastCache =
                    GetAllCacheHistories()
                        .Where(t => t.DataType == cacheKey)
                        .OrderByDescending(r => r.CacheToDateTime)
                        .FirstOrDefault();
                if (lastCache == null)
                {
                    return null;
                }

                //return lastCache.Data.FromJson<T>();
                return
                    typeof (T).GetType().IsSerializable
                        ? lastCache.DataCompress.FromSerializer<T>()
                        : lastCache.DataCompress.GzipDecompressToString().FromJson<T>();
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        ///     The get all cache histories.
        /// </summary>
        /// <returns>
        ///     The <see cref="List" />.
        /// </returns>
        public List<CacheHistory> GetAllCacheHistories()
        {
            //return 
            //_cacheData.GetOrSet(
            //() =>
            //    {
            //        Logger.Debug(this.GetType().FullName + " SQLite Config".Add(_configuration.ToJsonNullIgnore()));
            try
            {
                //Logger.Info($"GetAllCacheHistories: Db State {DataContext.Database.Connection.State}");

                return _cacheData.GetRuntimeData<List<CacheHistory>>("GetAllCacheHistories") 
                            ??_cacheData.GetOrSetRuntimeData(
                                () => DataContext.CacheHistory.ToList(),
                                "GetAllCacheHistories");

                //lock (currentFunc)
                //{
                //    if (currentFunc.Exists(w => w == "GetAllCacheHistories"))
                //    {
                //        if (_cacheHistories != null && _cacheHistories.Any())
                //        {
                //            Logger.Debug("GetAllCacheHistories: is running. return last");
                //            return _cacheHistories;
                //        }
                //        else
                //        {
                //            Logger.DebugFormat("GetAllCacheHistories: is running. But Histories is no data?{0}",
                //                _cacheHistories?.Count);
                //        }
                //    }

                //    currentFunc.Add("GetAllCacheHistories");
                //    if (!DataContext.Database.Connection.State.HasFlag(ConnectionState.Open))
                //    {
                //        DataContext.Database.Connection.Open();
                //    }

                //    //Logger.Info($"GetAllCacheHistories: Db State {DataContext.Database.Connection.State}");
                //    _cacheHistories = _cacheData.GetOrSetRuntimeData(()=> DataContext.CacheHistory.ToList(), "GetAllCacheHistories") ;
                //    _cacheData.CleanCache();
                //}

                ////Logger.Debug($"GetAllCacheHistories: # of Cache: " + _cacheHistories.Count);
                ////Logger.DebugFormat("GetAllCacheHistories: {0} = {1} ",
                ////    DataContext.Database.Connection.ConnectionString,
                ////    DataContext.Database.Connection.ToJson());

                //return _cacheHistories;
            }
            catch (Exception exp)
            {
                //http://stackoverflow.com/questions/6033638/an-object-with-the-same-key-already-exists-in-the-objectstatemanager-the-object
                //  Todo:           System.ArgumentException: An item with the same key has already been added.
                //             於 System.ThrowHelper.ThrowArgumentException(ExceptionResource resource)
                //於 System.Collections.Generic.Dictionary`2.Insert(TKey key, TValue value, Boolean add)
                //於 System.Data.Entity.Core.Objects.ObjectStateManager.AddEntityEntryToDictionary(EntityEntry entry, EntityState state)
                //於 System.Data.Entity.Core.Objects.ObjectStateManager.AddEntry(IEntityWrapper wrappedObject, EntityKey passedKey, EntitySet entitySet, String argumentName, Boolean isAdded)
                //於 System.Data.Entity.Core.Common.Internal.Materialization.Shaper.HandleEntityAppendOnly[TEntity](Func`2 constructEntityDelegate, EntityKey entityKey, EntitySet entitySet)
                //於 lambda_method(Closure, Shaper)
                //於 System.Data.Entity.Core.Common.Internal.Materialization.Coordinator`1.ReadNextElement(Shaper shaper)
                //於 System.Data.Entity.Core.Common.Internal.Materialization.Shaper`1.SimpleEnumerator.MoveNext()
                //於 System.Collections.Generic.List`1..ctor(IEnumerable`1 collection)
                //於 System.Linq.Enumerable.ToList[TSource](IEnumerable`1 source)
                //於 FSHelper.Repo.SqLite.SqLiteCacheRepository.GetAllCacheHistories()
                Logger.Error("GetAllCacheHistories: error", exp);
                return new List<CacheHistory>();
            }
            finally
            {
                lock (currentFunc)
                {
                    currentFunc.Remove("GetAllCacheHistories");
                }
            }

            //    },
            //_configuration.DbPath + this.GetType().FullName,
            //_configuration.CacheMemoryTimeSpan);
        }

        /// <summary>
        ///     The cache history db clean.
        /// </summary>
        /// <param name="dataType">
        ///     The data type.
        /// </param>
        /// <returns>
        ///     The <see cref="OperationStatus" />.
        /// </returns>
        public OperationStatus CacheHistoryDbClean(string dataType)
        {
            try
            {
                var unixTime = DateTime.Now.AddSeconds(-1).DateTimeToUnixTimestamp();

                return DeleteCacheHistories(r => r.DataType == dataType && r.CacheToUnixTime < unixTime);
            }
            catch (Exception exp)
            {
                Logger.Error("CacheHistoryDbClean: error", exp);
                return OperationStatus.CreateFromException("Cannot CacheHistoryDbClean: ".Add(exp.Message), exp);
            }
        }

        /// <summary>
        ///     The delete cache history.
        /// </summary>
        /// <param name="historyId">
        ///     The history id.
        /// </param>
        /// <returns>
        ///     The <see cref="OperationStatus" />.
        /// </returns>
        public OperationStatus DeleteCacheHistory(long historyId)
        {
            var optStatus = new OperationStatus {Status = true};
            try
            {
                DataContext.CacheHistory.RemoveRange(DataContext.CacheHistory.Where(c => c.Id == historyId));

                optStatus.RecordsAffected = SaveDbCache();

                return optStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("DeleteCacheHistory: error", exp);
                return OperationStatus.CreateFromException("Cannot save cache History".Add(exp.Message), exp);
            }
        }

        //public List<CacheHistory> GetCacheHistories()
        //{
        //    try
        //    {
        //        return DataContext.CacheHistory.ToList();
        //    }
        //    catch (Exception exp)
        //    {
        //        Logger.Error("GetCacheHistories: Error", exp);
        //        return new List<CacheHistory>();
        //    }

        //} 

        public List<CacheInformation> GetCacheInformations()
        {
            try
            {
                return DataContext.CacheHistory
                    .Select(c => new CacheInformation
                    {
                        DataId = c.DataType,
                        CacheToDateTime = c.CacheToDateTime,
                        CacheType = "SqLiteCache"
                    })
                    .ToList();
            }
            catch (Exception exp)
            {
                Logger.Error("GetCacheInformations Error:", exp);
                return new List<CacheInformation>
                {
                    new CacheInformation
                    {
                        Message = exp.Message,
                        DataId = "GetCacheInformations.Exception",
                        CacheType = "SqLiteCache"
                    },
                    new CacheInformation
                    {
                        Message = exp.InnerException?.Message,
                        DataId = "GetCacheInformations.InnerException",
                        CacheType = "SqLiteCache"
                    }
                };
            }
        }

        public List<CacheInformation> CleanCacheHistory()
        {
            try
            {
                DataContext.CacheHistory.RemoveRange(DataContext.CacheHistory);

                var affect = SaveDbCache();
                DataContext.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, "VACUUM;");
                Logger.Debug($"CleanCacheHistory : # of change: {affect}");
                return GetCacheInformations();
            }
            catch (Exception exp)
            {
                Logger.Error("CleanCacheHistory Error:", exp);
                return new List<CacheInformation>
                {
                    new CacheInformation
                    {
                        Message = exp.Message,
                        DataId = "CleanCacheHistory.Exception",
                        CacheType = "SqLiteCache"
                    },
                    new CacheInformation
                    {
                        Message = exp.InnerException?.Message,
                        DataId = "CleanCacheHistory.InnerException",
                        CacheType = "SqLiteCache"
                    }
                };
            }
        }

        /// <summary>
        ///     The delete cache histories.
        /// </summary>
        /// <param name="predicate">
        ///     The predicate.
        /// </param>
        /// <returns>
        ///     The <see cref="OperationStatus" />.
        /// </returns>
        public OperationStatus DeleteCacheHistories(Expression<Func<CacheHistory, bool>> predicate)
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
                var records = query.ToList();

                if (records.Any())
                {
                    optStatus.Message = "DeleteCacheHistories Will Delete # " + records.Count;

                    DataContext.CacheHistory.RemoveRange(records);
                    //var numChange = DataContext.SaveChanges();

                    // http://stackoverflow.com/questions/31127676/vacuum-sqlite-database-with-entityframework-6-1
                    //todo: tolong
                    //DataContext.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, "VACUUM;");
                    Logger.Debug("DeleteCacheHistories Deleted #" + records.Count);
                }

                return optStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("DeleteCacheHistories Delete Error.", exp);
                return OperationStatus.CreateFromException("DeleteCacheHistories error.".Add(exp.Message), exp);
            }
        }

        public T GetLast<T>(object dependsOn) where T : class, new()
        {
            var cacheKey = GetCacheKey(dependsOn);

            return GetLastCacheData<T>(cacheKey);
        }

        public List<CacheHistory> UpdateAllCacheHistories()
        {
            try
            {
                return _cacheData.GetOrUpdateRuntimeData(() => DataContext.CacheHistory.ToList(), "GetAllCacheHistories");
            }
            catch (Exception exp)
            {
                Logger.Error($"UpdateAllCacheHistories: Error", exp);
            }
            return new List<CacheHistory>();
        }

        public int SaveDbCache()
        {
            try
            {
                lock (SaveLock)
                {
                    //Logger.Info($"SaveDbCache: Db State {DataContext.Database.Connection.State}");

                    if (!DataContext.Database.Connection.State.HasFlag(ConnectionState.Open))
                    {
                        DataContext.Database.Connection.Open();
                    }
                    //Logger.Info($"SaveDbCache: Db State {DataContext.Database.Connection.State}");

                    var saved = DataContext.SaveChanges();
                    UpdateAllCacheHistories();
                    Logger.DebugFormat("SaveDbCache: # {0} saved. @ {1} ", saved,
                        DataContext.Database.Connection.ConnectionString);
                    return saved;
                }
            }
            catch (Exception exp)
            {
                //The changes to the database were committed successfully, but an error occurred while updating the object context. The ObjectContext might be in an inconsistent state.Inner exception message: Saving or accepting changes failed because more than one entity of type 'FSHelper.Repo.SqLite.Model.CacheHistory' have the same primary key value. Ensure that explicitly set primary key values are unique.Ensure that database - generated primary keys are configured correctly in the database and in the Entity Framework model. Use the Entity Designer for Database First/ Model First configuration.Use the 'HasDatabaseGeneratedOption" fluent API or 'DatabaseGeneratedAttribute' for Code First configuration. ---> System.InvalidOperationException: Saving or accepting changes failed because more than one entity of type 'FSHelper.Repo.SqLite.Model.CacheHistory' have the same primary key value. Ensure that explicitly set primary key values are unique. Ensure that database-generated primary keys are configured correctly in the database and in the Entity Framework model. Use the Entity Designer for Database First/Model First configuration. Use the 'HasDatabaseGeneratedOption" fluent API or 'DatabaseGeneratedAttribute' for Code First configuration.
                //             at System.Data.Entity.Core.Objects.ObjectStateManager.FixupKey(EntityEntry entry)
                //at System.Data.Entity.Core.Objects.EntityEntry.AcceptChanges()
                //at System.Data.Entity.Core.Objects.ObjectContext.AcceptAllChanges()

                Logger.Error($"SaveDbCache:  Error {DataContext.Database.Connection.ConnectionString}",
                    exp);
            }

            return 0;
        }

        /// <summary>
        ///     The save db cache history key.
        /// </summary>
        /// <param name="cacheKey">
        ///     The cache key.
        /// </param>
        /// <param name="cacheObj">
        ///     The cache obj.
        /// </param>
        /// <param name="duration">
        ///     The duration.
        /// </param>
        /// <returns>
        ///     The <see cref="OperationStatus" />.
        /// </returns>
        private OperationStatus SaveDbCacheHistoryKey<T>(string cacheKey, T cacheObj, TimeSpan duration)
            where T : class, new()
        {
            var optStatus = new OperationStatus {Status = true};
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

                CacheHistoryDbClean(cacheKey);


                Logger.DebugFormat("SaveDbCacheHistoryKey: id: {0} Cached {1}, until: {2} @{3}/{4}",
                    cacheKey,
                    cacheObj.GetType().FullName,
                    cacheObject.CacheToDateTime,
                    DataContext.Database.Connection.ConnectionString,
                    DataContext.Database.Connection.Database);
                optStatus.RecordsAffected = SaveDbCache();

                return optStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveDbCacheHistoryKey Error".Add(exp.Message, _configuration.ToJsonNullIgnore()));
                return OperationStatus.CreateFromException("Cannot save cache History".Add(exp.Message), exp);
            }
        }

        /// <summary>
        ///     The get db cache data.
        /// </summary>
        /// <param name="cacheKey">
        ///     The cache key.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        ///     The <see cref="object" />.
        /// </returns>
        private T GetDbCacheData<T>(string cacheKey) where T : class, new()
        {
            try
            {
                var unixTime = DateTime.Now.DateTimeToUnixTimestamp();
                var thisCache =
                    GetAllCacheHistories()
                        .Where(t => t.DataType == cacheKey && t.CacheToUnixTime >= unixTime)
                        .OrderByDescending(o => o.CacheToDateTime)
                        .FirstOrDefault();
                if (thisCache == null)
                {
                    return null;
                }

                Logger.Debug("Get Data From GetDbCacheData: " + cacheKey);
                //return thisCache.Data.FromJson<T>();
                return
                    typeof (T).IsSerializable
                        ? thisCache.DataCompress.FromSerializer<T>()
                        : thisCache.DataCompress.GzipDecompressToString().FromJson<T>();
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        ///     The get cache key.
        /// </summary>
        /// <param name="getItemCallBack">
        ///     The get item call back.
        /// </param>
        /// <param name="dependsOn">
        ///     The depends on.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public string GetCacheKey<T>(Func<T> getItemCallBack, object dependsOn) where T : class
        {
            if (dependsOn.ToJson().IsEmpty())
            {
                return (getItemCallBack.GetType().FullName).HashSha1();
            }
            return GetCacheKey(dependsOn);
        }

        public string GetCacheKey(object dependsOn)
        {
            return (dependsOn.ToJsonNullIgnore()).HashSha1();
        }
    }
}