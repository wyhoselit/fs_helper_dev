// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SqlLiteCacheRepository.cs" company="">
//   
// </copyright>
// <summary>
//   The sql lite cache repository.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FSHelper.Repo.SqLite
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.SQLite;
    using System.Diagnostics;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;
    using System.Threading;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;
    using Foreshow.Helper.Repository;
    using Foreshow.Helper.Windows;

    using FSHelper.Repo.SqLite.Model;

    using log4net;

    #endregion

    /// <summary>
    ///     The sql lite cache repository.
    /// </summary>
    public class SqlLiteCacheRepository : RepositoryBase<SqlLiteCacheDbContext>, ISqlLiteCacheRepository
    {
        /// <summary>
        ///     The cache lock object.
        /// </summary>
        private static readonly object CacheLockObject = new object();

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
            string cacheKey = GetCacheKey(getItemCallBack, dependsOn);
            T item = (isDataChanged) ? null : GetDbCacheData<T>(cacheKey) as T;
            if (item == null)
            {
                lock (CacheLockObject)
                {
                    item = getItemCallBack();

                    if (item.IsNotNull())
                    {
                        SaveDbCacheHistoryKey(cacheKey, item, duration);
                    }
                    else
                    {
                        Logger.Warn("Canot get Data. Return Last Cache.");
                        item = GetLastCacheData<T>(cacheKey) as T;
                    }
                }
            }

            return item;
        }

        public T GetLast<T>(Func<T> getItemCallBack, object dependsOn) where T : class, new()
        {
            string cacheKey = GetCacheKey(getItemCallBack, dependsOn);

            return GetLastCacheData<T>(cacheKey) as T;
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
                DataContext.SaveChanges();

                CacheHistoryDbClean(cacheKey);

                Logger.Debug(
                    "SaveDbCacheHistoryKey: Cached " + cacheObject.DataType + " until: " + cacheObject.CacheToDateTime);

                return optStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveDbCacheHistoryKey Error".Add(exp.Message, _configuration.ToJsonNullIgnore()));
                return OperationStatus.CreateFromException("Cannot save cache History".Add(exp.Message), exp);
            }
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
            var optStatus = new OperationStatus { Status = true };
            try
            {
                var cacheObject = cacheObj.ToCacheHistory(cacheObj.GetType().FullName, _configuration.CacheDbTimeSpan);
                DataContext.CacheHistory.Add(cacheObject);
                DataContext.SaveChanges();
                CacheHistoryDbClean(cacheObject.GetType().Name);

                Logger.Debug(
                    "Saved Cache " + cacheObject.DataType + " in " + _configuration.DbPath + " until: "
                    + cacheObject.CacheToDateTime);
                return optStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveCacheHistory Error. ".Add(exp.Message), exp);
                return OperationStatus.CreateFromException("Cannot save cache History".Add(exp.Message), exp);
            }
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
        private object GetDbCacheData<T>(string cacheKey) where T : class, new()
        {
            try
            {
                var unixTime = DateTime.Now.DateTimeToUnixTimestamp();
                var thisCache =
                    this.GetAllCacheHistories()
                        .Where(t => t.DataType == cacheKey && t.CacheToUnixTime > unixTime)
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
        private string GetCacheKey<T>(Func<T> getItemCallBack, object dependsOn) where T : class
        {
            return (getItemCallBack.GetType().FullName + dependsOn.ToJsonNullIgnore()).HashSha1();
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
        public object GetLastCacheData<T>(string cacheKey) where T : class, new()
        {
            try
            {
                var lastCache =
                    this.GetAllCacheHistories()
                        .Where(t => t.DataType == cacheKey)
                        .OrderByDescending(r => r.CacheToDateTime)
                        .FirstOrDefault();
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

        /// <summary>
        ///     The get all cache histories.
        /// </summary>
        /// <returns>
        ///     The <see cref="List" />.
        /// </returns>
        public List<CacheHistory> GetAllCacheHistories()
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                        Logger.Debug(this.GetType().FullName + " SQLite Config".Add(_configuration.ToJsonNullIgnore()));

                        var cacheList = DataContext.CacheHistory.ToList();

                        Logger.Debug("# of Cache: " + cacheList.Count);
                        Logger.Debug(
                            _configuration.DbPath + " = " + _configuration.DbPath.GetFileSize().ToDisplayNumber("b"));
                        return cacheList;
                    },
                _configuration.DbPath + this.GetType().FullName,
                _configuration.CacheMemoryTimeSpan);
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
                var unixTime = DateTime.Now.DateTimeToUnixTimestamp();

                return DeleteCacheHistories(r => r.DataType == dataType && r.CacheToUnixTime < unixTime);
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("Cannot CacheHistoryDbClean".Add(exp.Message), exp);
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
            var optStatus = new OperationStatus { Status = true };
            try
            {
                DataContext.CacheHistory.RemoveRange(DataContext.CacheHistory.Where(c => c.Id == historyId));
                DataContext.SaveChanges();

                return optStatus;
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("Cannot save cache History".Add(exp.Message), exp);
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
                var records = query.ToList();

                if (records.Any())
                {
                    optStatus.Message = "DeleteCacheHistories Will Delete # " + records.Count;

                    DataContext.CacheHistory.RemoveRange(records);
                    DataContext.SaveChanges();

                    // http://stackoverflow.com/questions/31127676/vacuum-sqlite-database-with-entityframework-6-1
                    //todo: tolong
                    //DataContext.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, "VACUUM;");
                    Logger.Debug("DeleteCacheHistories Deleted #" + records.Count);
                }

                return optStatus;
            }
            catch (Exception exp)
            {
                Logger.Error(this.GetType().FullName + " Delete Error.".Add(exp.Message), exp);
                return OperationStatus.CreateFromException("DeleteCacheHistories error.".Add(exp.Message), exp);
            }
        }

        #region InitRepo

        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _configuration.
        /// </summary>
        private static SqLiteConfiguration _configuration;

        /// <summary>
        ///     The _cache data.
        /// </summary>
        private ICache _cacheData = new InMemoryCache();

        /// <summary>
        ///     Initializes a new instance of the <see cref="SqlLiteCacheRepository" /> class.
        /// </summary>
        public SqlLiteCacheRepository()
            : this(new SqLiteConfiguration())
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SqlLiteCacheRepository" /> class.
        /// </summary>
        /// <param name="sqlLitePath">
        ///     The sql lite path.
        /// </param>
        public SqlLiteCacheRepository(string sqlLitePath)
            : this(new SqLiteConfiguration(sqlLitePath))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SqlLiteCacheRepository" /> class.
        /// </summary>
        /// <param name="configuration">
        ///     The configuration.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// </exception>
        public SqlLiteCacheRepository(SqLiteConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("configuration");
            }

            _configuration = configuration;
        }

        public virtual string AssemblyFileVersion
        {
            get
            {
                return FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion;
            }
        }

        /// <summary>
        ///     Gets the sq lite configuration.
        /// </summary>
        public virtual SqLiteConfiguration SqLiteConfiguration
        {
            get
            {
                return _configuration;
            }
        }

        /// <summary>
        ///     Gets the get connection string.
        /// </summary>
        public static string GetConnectionString
        {
            get
            {
                return _configuration.DbPath;
            }
        }

        public static SQLiteConnection GetSQLiteConnection
        {
            get
            {
                return new SQLiteConnection
                           {
                               ConnectionString =
                                   new SQLiteConnectionStringBuilder
                                       {
                                           DataSource =
                                               _configuration.DbPath,
                                           ForeignKeys = true,
                                           DateTimeFormat =
                                               SQLiteDateFormats
                                               .UnixEpoch,
                                           DateTimeKind =
                                               DateTimeKind.Utc
                                       }
                                   .ConnectionString
                           };
            }
        }

        #endregion
    }
}