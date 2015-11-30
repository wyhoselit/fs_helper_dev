using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Repo.SqLite
{
    using System.Linq.Expressions;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;
    using Foreshow.Helper.Repository;

    using FSHelper.Repo.SqLite.Model;

    using log4net;

    public class SqlLiteCacheRepository: RepositoryBase<SqlLiteCacheDbContext>
    {
        public CacheHistory GetLastCacheHistory<T>()
            where T: class 
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                        var thisType = typeof(T).Name;

                      var lastCache =  this.GetAllCacheHistories()
                            .Where(t => t.DataType == thisType)
                            .OrderByDescending(r => r.RetrievalDateTime)
                            .First();
                        return lastCache;

                },
                    typeof(T).Name,
                    _configuration.CacheMemoryTimeSpan
                );
        }

        public List<CacheHistory> GetAllCacheHistories()
        {
          return   _cacheData.GetOrSet(
                () =>
                    {
                            return DataContext.CacheHistory.ToList();
                    },
                    "AllCacheHistory",
                    _configuration.CacheMemoryTimeSpan
                );
        }

        public OperationStatus CacheHistoryDbClean(string dataType)
        {
            var optStatus = new OperationStatus() { Status = true };
            try
            {
                DataContext.CacheHistory.RemoveRange(
                    r =>
                    r.DataType == dataType
                    && DateTime.Now.Subtract(r.RetrievalDateTime) > _configuration.CacheDbTimeSpan);
               DataContext.SaveChanges();
                return optStatus;

            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("Cannot save cache History".Add(exp.Message), exp);
            }
        }


        public OperationStatus SaveCacheHistory(Object cacheObj)
        {
            var optStatus = new OperationStatus() { Status = true };
            try
            {
                   var cacheObject = cacheObj.ToCacheHistory();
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
                var records = DataContext.CacheHistory.Where(predicate).ToList();
                if (records.Any())
                {
                    optStatus.Message = "Will Delete #" + records.Count;
                    DataContext.CacheHistory.RemoveRange(records);
                    DataContext.SaveChanges();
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

        public SqlLiteCacheRepository(SqLiteConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("configuration");
            }

            _configuration = configuration;

        }

        public static string GetSqlConnectionString
        {
            get
            {
                return _configuration.DbPath;
            }

        }
        
        #endregion
    }
}
