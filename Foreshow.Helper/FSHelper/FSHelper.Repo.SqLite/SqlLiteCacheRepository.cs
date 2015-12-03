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
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;
    using Foreshow.Helper.Repository;
    using Foreshow.Helper.Windows;

    using FSHelper.Repo.SqLite.Model;

    using log4net;

    #endregion

    /// <summary>
    /// The sql lite cache repository.
    /// </summary>
    public class SqlLiteCacheRepository : RepositoryBase<SqlLiteCacheDbContext>, ISqlLiteCacheRepository
    {
        /// <summary>
        /// The cache lock object.
        /// </summary>
        private static readonly object CacheLockObject = new object();

        /// <summary>
        /// The empty object.
        /// </summary>
        private static string emptyObject = new object().ToJson();

        /// <summary>
        /// The empty list.
        /// </summary>
        private static string emptyList = new List<object>().ToJson();

        /// <summary>
        /// The get or set.
        /// </summary>
        /// <param name="getItemCallBack">
        /// The get item call back.
        /// </param>
        /// <param name="dependsOn">
        /// The depends on.
        /// </param>
        /// <param name="duration">
        /// The duration.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="T"/>.
        /// </returns>
        public T GetOrSet<T>(Func<T> getItemCallBack, object dependsOn, TimeSpan duration) where T : class, new()
        {
            string cacheKey = GetCacheKey(getItemCallBack, dependsOn);
            T item = GetDbCacheData<T>(cacheKey) as T;
            if (item == null)
            {
                lock (CacheLockObject)
                {
                    item = getItemCallBack();

                    if (item.IsNotNull() && item.ToJson() != emptyObject && item.ToJson() != emptyList)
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

        /// <summary>
        /// The save db cache history key.
        /// </summary>
        /// <param name="cacheKey">
        /// The cache key.
        /// </param>
        /// <param name="cacheObj">
        /// The cache obj.
        /// </param>
        /// <param name="duration">
        /// The duration.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        private OperationStatus SaveDbCacheHistoryKey(string cacheKey, object cacheObj, TimeSpan duration)
        {
            var optStatus = new OperationStatus { Status = true };
            try
            {
                var cacheObject = cacheObj.ToCacheHistory(cacheKey, duration);
                DataContext.CacheHistory.Add(cacheObject);
                DataContext.SaveChanges();
                CacheHistoryDbClean(cacheKey);

                return optStatus;
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("Cannot save cache History".Add(exp.Message), exp);
            }
        }

        /// <summary>
        /// The get db cache data.
        /// </summary>
        /// <param name="cacheKey">
        /// The cache key.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="object"/>.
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
                        .First();
                if (thisCache == null)
                {
                    return null;
                }

                Logger.Debug("Get Data From SQLite Repo.");
                return thisCache.Data.FromJson<T>();
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// The get cache key.
        /// </summary>
        /// <param name="getItemCallBack">
        /// The get item call back.
        /// </param>
        /// <param name="dependsOn">
        /// The depends on.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        private string GetCacheKey<T>(Func<T> getItemCallBack, object dependsOn) where T : class
        {
            return (getItemCallBack.GetType().FullName + dependsOn.ToJson()).HashSha1();
        }

        /// <summary>
        /// The get last cache data.
        /// </summary>
        /// <param name="cacheKey">
        /// The cache key.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="object"/>.
        /// </returns>
        public object GetLastCacheData<T>(string cacheKey) where T : class, new()
        {
            try
            {
                var lastCache =
                    this.GetAllCacheHistories()
                        .Where(t => t.DataType == cacheKey)
                        .OrderByDescending(r => r.CacheToDateTime)
                        .First();
                if (lastCache == null)
                {
                    return null;
                }

                return lastCache.Data.FromJson<T>();
                
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// The get all cache histories.
        /// </summary>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<CacheHistory> GetAllCacheHistories()
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                        Logger.Debug("Cache Folder: " + _configuration.DbPath);
                        var cacheList = DataContext.CacheHistory.ToList();
                        Logger.Debug("# of Cache: " + cacheList.Count);
                        Logger.Debug("size of Cache: " + _configuration.DbPath.GetFileSize().ToDisplayNumber("b"));
                        return cacheList;
                    }, 
                "AllCacheHistory", 
                _configuration.CacheMemoryTimeSpan);
        }

        /// <summary>
        /// The cache history db clean.
        /// </summary>
        /// <param name="dataType">
        /// The data type.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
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
        /// The save cache history.
        /// </summary>
        /// <param name="cacheObj">
        /// The cache obj.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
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

                return optStatus;
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("Cannot save cache History".Add(exp.Message), exp);
            }
        }

        /// <summary>
        /// The delete cache history.
        /// </summary>
        /// <param name="historyId">
        /// The history id.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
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
        /// The delete cache histories.
        /// </summary>
        /// <param name="predicate">
        /// The predicate.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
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
                    optStatus.Message = "Will Delete #" + records.Count;
                    DataContext.CacheHistory.RemoveRange(records);
                    DataContext.SaveChanges();

                    // http://stackoverflow.com/questions/31127676/vacuum-sqlite-database-with-entityframework-6-1
                    DataContext.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction, "VACUUM;");
                }

                return optStatus;
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("Cannot save cache History".Add(exp.Message), exp);
            }
        }

        #region InitRepo

        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The _configuration.
        /// </summary>
        private static SqLiteConfiguration _configuration;

        /// <summary>
        /// The _cache data.
        /// </summary>
        private ICache _cacheData = new InMemoryCache();

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLiteCacheRepository"/> class.
        /// </summary>
        public SqlLiteCacheRepository()
            : this(new SqLiteConfiguration())
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLiteCacheRepository"/> class.
        /// </summary>
        /// <param name="sqlLitePath">
        /// The sql lite path.
        /// </param>
        public SqlLiteCacheRepository(string sqlLitePath)
            : this(new SqLiteConfiguration(sqlLitePath))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLiteCacheRepository"/> class.
        /// </summary>
        /// <param name="configuration">
        /// The configuration.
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
            Logger.Debug("SQLite Config".Add(
                _configuration.ToJson()
                ));
        }

        /// <summary>
        /// Gets the sq lite configuration.
        /// </summary>
        public virtual SqLiteConfiguration SqLiteConfiguration
        {
            get
            {
                return _configuration;
            }
        }

        /// <summary>
        /// Gets the get connection string.
        /// </summary>
        public static string GetConnectionString
        {
            get
            {
                return _configuration.DbPath;
            }
        }

        #endregion
    }
}