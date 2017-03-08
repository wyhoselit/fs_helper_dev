using FSHelper.Scom.Repository.Helper;

namespace FSHelper.Scom.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Security.Cryptography;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FSHelper.Scom.Model;
    using FSHelper.Scom.Repository.Performance;

    #endregion

    public partial class ScomRepository
    {
        public ScomPerformanceDataViews GetAllPerformanceDataViews()
        {
            return _cacheData.GetOrSet(
                () =>
                {
                    Logger.DebugFormat("Scom GetAllPerformanceDataViews {0} Memory Cache Until: {1} ",
                                   _scomConfiguration.GetConfigId(),
                                DateTime.Now.Add(_cacheTimeSpan)
                                );
                    return GetAllPerformanceDataViewsFromDb();
                },
                "GetAllPerformanceDataViews" + GetSqlConnectionString,
                _cacheTimeSpan);
        }

        public ScomPerformanceDataViews GetAllPerformanceDataViewsFromCache()
        {
            //http://stackoverflow.com/questions/32372167/convert-sql-server-query-to-linq-query/32372420#32372420
            return _sqLiteCache.GetOrSet(
                () =>
                {
                    Logger.DebugFormat("Scom GetAllPerformanceDataViewsFromCache {0} Sqlite Cache Until: {1} ",
                                 _scomConfiguration.GetConfigId(),
                                DateTime.Now.Add(_cacheTimeSpan)
                                );
                    return GetAllPerformanceDataViewsFromDb();
                },
                this.GetType().FullName + GetSqlConnectionString,
                _scomConfiguration.CacheDatabaseTime);
        }

        public ScomPerformanceDataViews GetPerformanceDataViews()
        {
            return GetPerformanceDataViews(new ScomPerformanceDataFilter());
        }

        public ScomPerformanceDataViews GetPerformanceDataViews(List<ScomPerformanceDataFilter> filters)
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                        var perfDataDb = GetAllPerformanceDataViewsFromDb();
                        foreach (var filter in filters)
                        {
                            perfDataDb = perfDataDb.Filter(filter);
                        }
                        //Logger.DebugFormat("Scom GetPerformanceDataViews {0} Memory Cache Until: {1} ",
                        //            this.GetType().FullName + filters.ToJsonNullIgnore() + GetSqlConnectionString,
                        //        DateTime.Now.Add(_cacheTimeSpan)
                        //        );
                        return perfDataDb;
                    },
                "GetPerformanceDataViews" + filters.ToJsonNullIgnore() + GetSqlConnectionString,
                _cacheTimeSpan);
        }

        public ScomPerformanceDataViews GetPerformanceDataViews(ScomPerformanceDataFilter filter)
        {
            return this.GetPerformanceDataViews(new List<ScomPerformanceDataFilter> { filter });
        }

        public async Task<ScomPerformanceDataViews> GetPerformanceDataViewsAsync()
        {
            try
            {
                return await this.GetAllPerformanceDataViewsFromDbAsync();

            }
            catch (Exception exp)
            {
                Logger.Error("GetPerformanceDataViewsAsync Error.", exp);
                return null;
            }
        }
        public async Task<ScomPerformanceDataViews> GetPerformanceDataViewsAsync(
            List<ScomPerformanceDataFilter> filters)
        {
            try
            {
                var perfDataDb = await this.GetAllPerformanceDataViewsFromDbAsync();

                foreach (var filter in filters)
                {
                    perfDataDb = perfDataDb.Filter(filter);
                }
                return perfDataDb;
            }
            catch (Exception exp)
            {
                Logger.Error("GetPerformanceDataViewsAsync Error.", exp);
                return null;
            }
        }
    }
}