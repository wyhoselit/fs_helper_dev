using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Repository.FsDashboard.Performance;

namespace FsWeb.Repository.Helpers
{

    #region

    #endregion

    public partial class FsDashboardEngine
    {
        private readonly SemaphoreSlim semaphoreSlimPerformance = new SemaphoreSlim(1);

        /// <summary>
        ///     Gets the get all fs db performance list.
        /// </summary>
        public FsDbPerformanceList GetAllFsDbPerformanceList
        {
            get
            {
                isDataChanged = false;
                var cacheData =
                    _cacheData.GetOrSet(
                        () =>
                        {
                            //Logger.DebugFormat("GetAllFsDbPerformanceList {0} Memory Cache Until: {1} ",
                            //     this.GetType().FullName ,
                            //     DateTime.Now.Add(_configuration.CacheRepoTime)
                            //     );
                            return
                                AsyncHelper.RunSync(
                                    () => GetFsDbPerformanceFromSqliteCacheAsync());
                        },
                        GetType().FullName + "GetAllFsDbPerformanceList",
                        _configuration.CacheRepoTime);

                if (cacheData.IsNull())
                {
                    if (isDataChanged)
                    {
                        Logger.Warn(
                            "GetAllFsDbPerformanceList No data found?".Add(_configuration.ToJsonNullIgnore()));
                    }
                    return new FsDbPerformanceList();
                }

                return cacheData;
            }
        }

        /// <summary>
        ///     The fs db performance filter.
        /// </summary>
        /// <param name="filter">
        ///     The filter.
        /// </param>
        /// <returns>
        ///     The <see cref="FsDbPerformanceList" />.
        /// </returns>
        public FsDbPerformanceList FsDbPerformanceFilter(FsDbPerformanceFilter filter)
        {
            return FsDbPerformanceFilter(new List<FsDbPerformanceFilter> {filter});
        }

        public FsDbPerformanceList FsDbPerformanceFilter(List<FsDbPerformanceFilter> filters)
        {
            return _cacheData.GetOrSet(
                () =>
                {
                    var perfList = GetAllFsDbPerformanceList; // may be null

                    //Logger.DebugFormat("FsDbPerformanceFilter {0} Memory Cache Until: {1} ",
                    //             GetType().FullName + filters.ToJsonNullIgnore(),
                    //             DateTime.Now.Add(_configuration.CacheRepoTime)
                    //             );


                    if (perfList.IsNull())
                    {
                        return new FsDbPerformanceList();
                    }

                    foreach (var filter in filters)
                    {
                        perfList = perfList.Filter(filter);
                        perfList.ApplyFormula(filter.Formula);
                    }
                    if (!perfList.Any())
                    {
                        if (isDataChanged)
                        {
                            Logger.Warn("FsDbPerformanceFilter: No data found?".Add(filters.ToJsonNullIgnore()));
                        }
                    }

                    return perfList;
                },
                GetType().FullName + filters.ToJsonNullIgnore(),
                _configuration.CacheRepoTime);
        }

        /// <summary>
        ///     The fs db health state filter.
        /// </summary>
        /// <param name="perfList">
        ///     The perf list.
        /// </param>
        /// <param name="filter">
        ///     The filter.
        /// </param>
        /// <returns>
        ///     The <see cref="FsDbPerformanceList" />.
        /// </returns>
        public FsDbPerformanceList FsDbPerformanceFilter(FsDbPerformanceList perfList, FsDbPerformanceFilter filter)
        {
            return _cacheData.GetOrSet(() => perfList.Filter(filter), filter, _configuration.CacheRepoTime);
        }

        public async Task<FsDbPerformanceList> GetFsDbPerformanceUpdateAsync()
        {
            await semaphoreSlimPerformance.WaitAsync();

            try
            {
                return await _sqLiteCache.GetAsync(
                    async () =>
                    {
                        Logger.DebugFormat("GetFsDbPerformanceUpdateAsync {0} Sqlite Cache Until: {1} ",
                                 "AllFsDbPerformances",
                                 DateTime.Now.Add(_configuration.CacheRepoTime)
                                 );

                        isDataChanged = true;
                        return await _webAppRepo.GetAllFsDbPerfListFromRepoAsync();
                    },
                    "AllFsDbPerformances",
                    _configuration.CacheRepoTime);
            }
            catch (Exception exp)
            {
                Logger.Error("GetFsDbPerformanceFromSqliteCacheAsync Error.", exp);
            }
            finally
            {
                //http://stackoverflow.com/questions/421797/what-really-happens-in-a-try-return-x-finally-x-null-statement
                // Code before return statement is executed
                // Expression in return statement is evaluated
                // finally block is executed
                // Result evaluated in step 2 is returned
                semaphoreSlimPerformance.Release();
            }
            return null;
        }

        public async Task<FsDbPerformanceList> GetFsDbPerformanceFromSqliteCacheAsync()
        {
            try
            {
                var fsdbConfig = _webAppRepo.GetFsDashboardConfig();
                var autoUpdateCache = (fsdbConfig.ContainsKey("AutoUpdateCache")
                                       && fsdbConfig["AutoUpdateCache"].Convert<bool>());
                if (autoUpdateCache)
                {
                    return await _sqLiteCache.GetLastAsync(
                        async () =>
                        {
                            Logger.Debug("GetFsDbPerformanceFromSqliteCacheAsyncGetLastAsync");
                            return await _webAppRepo.GetAllFsDbPerfListFromRepoAsync();
                        },
                        "AllFsDbPerformances",
                        _configuration.CacheRepoTime);
                }
                else
                {
                    Logger.Debug(
                    "GetFsDbPerformanceFromSqliteCacheAsyncGetLastAsync No AutoUpdate.");
                    return await GetFsDbPerformanceUpdateAsync();
                }
                
            }
            catch (Exception exp)
            {
                Logger.Error("GetFsDbPerformanceFromSqliteCacheAsyncGetLastAsync Error.", exp);
            }

            return null;
        }
    }
}