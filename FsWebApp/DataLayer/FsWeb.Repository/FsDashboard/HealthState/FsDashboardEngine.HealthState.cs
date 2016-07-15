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

    using FsWeb.Repository.FsDashboard.HealthState;

    using global::FsDashboard.Model;

    #endregion

    public partial class FsDashboardEngine
    {
        private SemaphoreSlim semaphoreSlimHealthState = new SemaphoreSlim(1);
        /// <summary>
        ///     Gets the get all fs db health state list.
        /// </summary>
        public FsDbHealthStateList GetAllFsDbHealthStateList
        {
            get
            {
                this.isDataChanged = false;
                var cacheData =
                    _cacheData.GetOrSet(
                        () =>
                        {
                            //Logger.DebugFormat("GetAllFsDbHealthStateList {0} Memory Cache Until: {1} ",
                            //    this.GetType().FullName,
                            //     DateTime.Now.Add(_configuration.CacheRepoTime)
                            //     );

                            return
                                AsyncHelper.RunSync(
                                    () => this.GetFsDbHealthStateFromSqliteCacheAsync());

                        },
                        this.GetType().FullName + ".GetAllFsDbHealthStateList",
                        this._configuration.CacheRepoTime);
                if (cacheData.IsNull())
                {
                    if (this.isDataChanged)
                    {
                        Logger.Warn(
                            "GetAllFsDbHealthStateList No data found?".Add(this._configuration.ToJsonNullIgnore()));
                    }
                    return new FsDbHealthStateList();
                }

                return cacheData;
            }
        }

        /// <summary>
        ///     The fs db health state filter.
        /// </summary>
        /// <param name="filter">
        ///     The filter.
        /// </param>
        /// <returns>
        ///     The <see cref="FsDbHealthStateList" />.
        /// </returns>
        public FsDbHealthStateList FsDbHealthStateFilter(FsDbHealthStateFilter filter)
        {
            return FsDbHealthStateFilter(new List<FsDbHealthStateFilter> { filter });
        }

        public FsDbHealthStateList FsDbHealthStateFilter(List<FsDbHealthStateFilter> filters)
        {
            return _cacheData.GetOrSet(
                () =>
                {
                    var stateList = this.GetAllFsDbHealthStateList;
                    foreach (var filter in filters)
                        stateList = stateList.Filter(filter);

                    //replace
                    if (!stateList.Any())
                    {
                        if (this.isDataChanged)
                        {
                            Logger.Warn("FsDbHealthStateFilter No data found?".Add(filters.ToJsonNullIgnore()));
                        }
                    }
                    //Logger.DebugFormat("GetAllFsDbHealthStateList {0} Memory Cache Until: {1} ",
                    //            "FsDbHealthStateFilter." + filters.ToJsonNullIgnore(),
                    //             DateTime.Now.Add(_configuration.CacheRepoTime)
                    //             );

                    return stateList;
                },
                "FsDbHealthStateFilter." + filters.ToJsonNullIgnore(),
                this._configuration.CacheRepoTime);
        }

        /// <summary>
        ///     The fs db health state filter.
        /// </summary>
        /// <param name="healthStateList">
        ///     The health state list.
        /// </param>
        /// <param name="filter">
        ///     The filter.
        /// </param>
        /// <returns>
        ///     The <see cref="FsDbHealthStateList" />.
        /// </returns>
        public FsDbHealthStateList FsDbHealthStateFilter(
            FsDbHealthStateList healthStateList,
            FsDbHealthStateFilter filter)
        {
            return _cacheData.GetOrSet(() =>
            {
                //Logger.DebugFormat("FsDbHealthStateFilter {0} Memory Cache Until: {1} ",
                //                 this.GetType().FullName + filter.ToJson(),
                //                 DateTime.Now.Add(_configuration.CacheRepoTime)
                //                 );
                return healthStateList.Filter(filter);
            }, this.GetType().FullName+ filter.ToJson(), 
            this._configuration.CacheRepoTime);
        }

        public async Task<FsDbHealthStateList> GetFsDbHealthStateFromUpdateAsync()
        {

            await semaphoreSlimHealthState.WaitAsync();
                
            try
            {
                
                return await _sqLiteCache.GetAsync(
                   async () =>
                        {
                            this.isDataChanged = true;
                            Logger.DebugFormat("GetFsDbHealthStateFromUpdateAsync {0} Sqlite Cache Until: {1} ",
                                   "AllFsDbHealthStates",
                               DateTime.Now.Add(_configuration.CacheRepoTime)
                               );

                            return await _webAppRepo.GetAllFsDbHealthStateFromRepoAsync();
                        },
                    "AllFsDbHealthStates",
                    this._configuration.CacheRepoTime);
            }
            catch (Exception exp)
            {
                Logger.Error("GetFsDbHealthStateFromUpdateAsync Error.", exp);
            }
            finally
            {
                semaphoreSlimHealthState.Release();
            }
            return null;
        }

        public async Task<FsDbHealthStateList> GetFsDbHealthStateFromSqliteCacheAsync()
        {
            //await semaphoreSlimHealthState.WaitAsync();

            //try
            //{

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
                            this.isDataChanged = true;
                            Logger.Debug("GetFsDbHealthStateFromSqliteCacheAsync GetLastAsync");
                            return await _webAppRepo.GetAllFsDbHealthStateFromRepoAsync();
                        },
                        "AllFsDbHealthStates",
                        this._configuration.CacheRepoTime);
                    }
                    else
                    {
                        Logger.Debug("GetFsDbHealthStateFromSqliteCacheAsync No AutoUpdate. Get UpdateAsync");
                        return await GetFsDbHealthStateFromUpdateAsync();
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("GetFsDbHealthStateFromSqliteCacheAsync Error.", exp);
                }
            //}
            //finally
            //{
            //    semaphoreSlimHealthState.Release();
            //}
            return null;
        }

    }
}