using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Repository.FsDashboard.HealthState;

namespace FsWeb.Repository.Helpers
{
    #region

    

    #endregion
   
    
    public partial class FsDashboardEngine
    {
        private readonly SemaphoreSlim semaphoreSlimHealthState = new SemaphoreSlim(1);
        private FsDbHealthStateList _lastFsDbHealthStateList;

        /// <summary>
        ///     Gets the get all fs db health state list.
        /// </summary>
        [Obsolete("Use FsDashboardRepository.GetAllFsDbHealthStateList")]
        public FsDbHealthStateList GetAllFsDbHealthStateList
        {
            get
            {
                isDataChanged = false;
                var cacheData =
                    _cacheData.GetOrSet(
                        () =>
                        {
                            //Logger.DebugFormat("GetAllFsDbHealthStateList {0} Memory Cache Until: {1} ",
                            //    this.GetType().FullName,
                            //     DateTime.Now.Add(_configuration.CacheRepoTime)
                            //     );
                            isDataChanged = true;
                            return
                                AsyncHelper.RunSync(
                                    () => GetFsDbHealthStateFromSqliteCacheAsync());
                        },
                        GetType().FullName + ".GetAllFsDbHealthStateList",
                        _configuration.CacheRepoTime);
                //fixed System.ArgumentNullException: Value cannot be null.
                if (cacheData.IsNull() || !cacheData.Any())
                {
                    if (isDataChanged)
                    {
                        Logger.Warn(
                            "GetAllFsDbHealthStateList No data found?".Add(_configuration.ToJsonNullIgnore()));
                    }

                    return _lastFsDbHealthStateList;
                }
                _lastFsDbHealthStateList = cacheData;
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
            return FsDbHealthStateFilter(new List<FsDbHealthStateFilter> {filter});
        }

        public FsDbHealthStateList FsDbHealthStateFilter(List<FsDbHealthStateFilter> filters)
        {
            return _cacheData.GetOrSet(
                () =>
                {
                    var stateList = GetAllFsDbHealthStateList;
                    foreach (var filter in filters)
                        stateList = stateList.Filter(filter);

                    //replace
                    if (stateList.IsNull() || !stateList.Any())
                    {
                        if (isDataChanged)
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
                _configuration.CacheRepoTime);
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
            }, GetType().FullName + filter.ToJson(),
                _configuration.CacheRepoTime);
        }

        public async Task<FsDbHealthStateList> GetFsDbHealthStateFromUpdateAsync()
        {
            await semaphoreSlimHealthState.WaitAsync();

            try
            {
                var data = await _sqLiteCache.GetAsync(
                    async () =>
                    {
                        isDataChanged = true;
                        Logger.DebugFormat("GetFsDbHealthStateFromUpdateAsync: {0} Sqlite Cache Until: {1} ",
                            "AllFsDbHealthStates",
                            DateTime.Now.Add(_configuration.CacheRepoTime)
                            );

                        return await _webAppRepo.GetAllFsDbHealthStateFromRepoAsync();
                    },
                    "AllFsDbHealthStates",
                    _configuration.CacheRepoTime);

                if (data == null || !data.Any())
                {
                    Logger.WarnFormat("GetFsDbHealthStateFromUpdateAsync: GetAsync nodata. return last");
                    return _lastFsDbHealthStateList;
                }
                _lastFsDbHealthStateList = data;
                return data;
            }
            catch (Exception exp)
            {
                Logger.Error("GetFsDbHealthStateFromUpdateAsync: Error.", exp);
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
                    var lastData = await _sqLiteCache.GetLastAsync(
                        async () =>
                        {
                            isDataChanged = true;
                            Logger.Debug("GetFsDbHealthStateFromSqliteCacheAsync: GetLastAsync");
                            return await _webAppRepo.GetAllFsDbHealthStateFromRepoAsync();
                        },
                        "AllFsDbHealthStates",
                        _configuration.CacheRepoTime);
                    if (lastData == null || !lastData.Any())
                    {
                        Logger.WarnFormat("GetFsDbHealthStateFromSqliteCacheAsync: GetLastAsync nodata. return last");
                        return _lastFsDbHealthStateList;
                    }
                    _lastFsDbHealthStateList = lastData;
                    return lastData;

                }
                Logger.Debug("GetFsDbHealthStateFromSqliteCacheAsync No AutoUpdate. Get UpdateAsync");
                return await GetFsDbHealthStateFromUpdateAsync();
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
            return _lastFsDbHealthStateList;
        }
    }
}