using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Repo.SqLite
{
    using System.Data.Entity;
    using System.IO;
    using System.Linq.Expressions;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;
    using Foreshow.Helper.Repository;
    using Foreshow.Helper.Windows;

    using FSHelper.Repo.SqLite.Model;

    using log4net;

    public class SqlLiteCacheRepository : RepositoryBase<SqlLiteCacheDbContext>, ISqlLiteCacheRepository
    {
        private static readonly object CacheLockObject = new object();
        private static string emptyObject = new object().ToJson();
        private static string emptyList = new List<object>().ToJson();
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

        private OperationStatus SaveDbCacheHistoryKey(string cacheKey, object cacheObj, TimeSpan duration)
        {
            var optStatus = new OperationStatus() { Status = true };
            try
            {
                
                   var cacheObject = cacheObj.ToCacheHistory(cacheKey,duration);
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

        private object GetDbCacheData<T>(string cacheKey)
            where T: class, new()
        {
            return _cacheData.GetOrSet(
                () =>
                    {

                        try
                        {
                            var unixTime = DateTime.Now.DateTimeToUnixTimestamp();
                            var thisCache =  this.GetAllCacheHistories()
                                    .Where(t => t.DataType == cacheKey
                                    && t.CacheToUnixTime > unixTime
                                )
                            .OrderByDescending(o => o.CacheToDateTime)
                            .First();
                            if (thisCache == null) return null;
                            Logger.Debug("Get Data From SQLite Repo.");
                            return thisCache.Data.FromJson<T>();
                        }
                        catch (Exception)
                        {
                            return null;
                        }

                    }
                , cacheKey
                , _configuration.CacheMemoryTimeSpan
                );
        }


        private string GetCacheKey<T>(Func<T> getItemCallBack, object dependsOn) where T : class
        {
            return (getItemCallBack.GetType().FullName + dependsOn.ToJson()).HashSha1();
        }

        public object GetLastCacheData<T>(string cacheKey)
            where T : class, new()
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                        try
                        {
                            var lastCache = this.GetAllCacheHistories()
                            .Where(t => t.DataType == cacheKey)
                            .OrderByDescending(r => r.CacheToDateTime)
                            .First();
                            if (lastCache == null) return null;
                            return lastCache.Data.FromJson<T>(); ;
                        }
                        catch (Exception)
                        {
                            return null;
                        }

                },
                    cacheKey,
                    _configuration.CacheMemoryTimeSpan
                );
        }

        public List<CacheHistory> GetAllCacheHistories()
        {
          return   _cacheData.GetOrSet(
                () =>
                    {
                        Logger.Debug("Cache Folder: " +_configuration.DbPath);
                            var cacheList =  DataContext.CacheHistory.ToList();
                        Logger.Debug("# of Cache: " +cacheList.Count);
                        Logger.Debug("size of Cache: " + _configuration.DbPath.GetFileSize().ToDisplayNumber("b"));
                        return cacheList;

                    },
                    "AllCacheHistory",
                    _configuration.CacheMemoryTimeSpan
                );
        }

        public OperationStatus CacheHistoryDbClean(string dataType)
        {
            try
            {
                
                var unixTime = DateTime.Now.DateTimeToUnixTimestamp();
               
                return DeleteCacheHistories(
                    r =>
                        r.DataType == dataType
                        &&
                        r.CacheToUnixTime < unixTime
                        );
                ;
 
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("Cannot CacheHistoryDbClean".Add(exp.Message), exp);
            }
        }


        public OperationStatus SaveCacheHistory(Object cacheObj)
        {
            var optStatus = new OperationStatus() { Status = true };
            try
            {
                   var cacheObject = cacheObj.ToCacheHistory(cacheObj.GetType().FullName,_configuration.CacheDbTimeSpan);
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

        public OperationStatus DeleteCacheHistory(long historyId)
        {
            var optStatus = new OperationStatus() { Status = true };
            try
            {
                DataContext.CacheHistory.RemoveRange(
                    DataContext.CacheHistory.Where(c => c.Id == historyId)
                    );
               DataContext.SaveChanges();

                return optStatus;

            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("Cannot save cache History".Add(exp.Message), exp);
            }
        }

        public OperationStatus DeleteCacheHistories(Expression<Func<CacheHistory, bool>> predicate)
        {
            var optStatus = new OperationStatus() { Status = true };
            try
            {
                if (predicate == null)
                {
                    optStatus.Message = "this will remove all. give some expression";
                    return optStatus;
                }
                var query = DataContext.CacheHistory.Where(predicate);
                //Logger.Debug("DeleteCache Histories Query".Add(
                //   query.ToString()
                //   ));
                var records = query.ToList();
                 

                if (records.Any())
                {
                    optStatus.Message = "Will Delete #" + records.Count;
                    DataContext.CacheHistory.RemoveRange(records);
                    DataContext.SaveChanges();
                    //http://stackoverflow.com/questions/31127676/vacuum-sqlite-database-with-entityframework-6-1
                    DataContext.Database
                        .ExecuteSqlCommand(
                        TransactionalBehavior.DoNotEnsureTransaction, 
                        "VACUUM;");

                }
                return optStatus;

            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("Cannot save cache History".Add(exp.Message), exp);
            }
        }
        #region InitRepo

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static SqLiteConfiguration _configuration;
        private ICache _cacheData = new InMemoryCache();
        public SqlLiteCacheRepository()
            : this(new SqLiteConfiguration())
        {

        }

        public SqlLiteCacheRepository(string sqlLitePath)
            :this(new SqLiteConfiguration(sqlLitePath))
        {
         }

        public SqlLiteCacheRepository(SqLiteConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("configuration");
            }
            
            _configuration = configuration;

        }

        public virtual SqLiteConfiguration SqLiteConfiguration
        {
            get
            {
                return _configuration;
            }
        }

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
