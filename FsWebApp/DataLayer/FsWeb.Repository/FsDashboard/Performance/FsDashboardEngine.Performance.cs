using System.Reflection;

namespace FsWeb.Repository.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FsWeb.Repository.FsDashboard.Performance;

    using global::FsDashboard.Model;

    #endregion

    public partial class FsDashboardEngine
    {
        private SemaphoreSlim semaphoreSlimPerformance = new SemaphoreSlim(1);

        /// <summary>
        ///     Gets the get all fs db performance list.
        /// </summary>
        public FsDbPerformanceList GetAllFsDbPerformanceList
        {
            get
            {
                this.isDataChanged = false;
                var cacheData =
                    _cacheData.GetOrSet(
                        () =>
                            {
                                return
                                    AsyncHelper.RunSync(
                                        () => this.GetFsDbPerformanceFromSqliteCacheAsync());
                            },
                        this.GetType().FullName,
                        this._configuration.CacheRepoTime);

                if (cacheData.IsNull())
                {
                    if (this.isDataChanged)
                    {
                        Logger.Warn(
                            "GetAllFsDbPerformanceList No data found?".Add(this._configuration.ToJsonNullIgnore()));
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
            return FsDbPerformanceFilter(new List<FsDbPerformanceFilter> { filter });
        }

        public FsDbPerformanceList FsDbPerformanceFilter(List<FsDbPerformanceFilter> filters)
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                        var perfList = GetAllFsDbPerformanceList; // may be null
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
                            if (this.isDataChanged)
                            {
                                Logger.Warn("FsDbPerformanceFilter: No data found?".Add(filters.ToJsonNullIgnore()));
                            }
                        }

                        return perfList;
                    },
                this.GetType().FullName + filters.ToJsonNullIgnore(),
                this._configuration.CacheRepoTime);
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
            return _cacheData.GetOrSet(() => perfList.Filter(filter), filter, this._configuration.CacheRepoTime);
        }

        public async Task<FsDbPerformanceList> GetFsDbPerformanceUpdateAsync()
        {
            await semaphoreSlimPerformance.WaitAsync();

            try
            {
                return await _sqLiteCache.GetAsync(
                    () =>
                    {
                        this.isDataChanged = true;
                        Logger.Debug("Get PerformanceList Async.");
                        return _webAppRepo.GetAllFsDbPerfListFromRepoAsync();
                    },
                    "AllFsDbPerformances",
                    this._configuration.CacheRepoTime);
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
                var  autoUpdateCache = (fsdbConfig.ContainsKey("AutoUpdateCache")
                                    && fsdbConfig["AutoUpdateCache"].Convert<bool>());
                if (autoUpdateCache)
                {
                    return await _sqLiteCache.GetLastAsync(
                    () =>
                    {
                        Logger.Debug(MethodBase.GetCurrentMethod().Name + " GetLastAsync");
                        return _webAppRepo.GetAllFsDbPerfListFromRepoAsync();
                    },
                    "AllFsDbPerformances",
                    this._configuration.CacheRepoTime);
                }
                else
                {
                    return await GetFsDbPerformanceUpdateAsync();
                }
            }
            catch (Exception exp)
            {
                Logger.Error(MethodBase.GetCurrentMethod().Name + " Error.", exp);
            }
          
            return null;
        }
    }
}