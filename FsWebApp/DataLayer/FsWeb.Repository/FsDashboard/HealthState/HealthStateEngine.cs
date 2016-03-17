namespace FsWeb.Repository.Helpers
{
    #region

    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper;

    using FsWeb.Repository.FsDashboard.HealthState;
    using FsWeb.Repository.Helpers.FsDashboard;

    using global::FsDashboard.Model;

    #endregion

    public partial class FsDashboardEngine
    {
        /// <summary>
        ///     Gets the get all fs db health state list.
        /// </summary>
        public FsDbHealthStateList GetAllFsDbHealthStateList
        {
            get
            {
                this.isDataChanged = false;
                return _cacheData.GetOrSet(
                    () =>
                        {
                            // Get From SQLiteCache
                            var stateList = _sqLiteCache.GetOrSet(
                                () =>
                                    {
                                        this.isDataChanged = true;
                                        return _webAppRepo.GetAllFsDbHealthStateFromRepo();
                                    },
                                this.GetType().FullName,
                                this._configuration.CacheRepoTime);

                            if (stateList.IsNull() || stateList.Count == 0)
                            {
                                _cacheData = new InMemoryCache();
                                if (this.isDataChanged)
                                {
                                    Logger.Warn("GetAllFsDbHealthStateList No data found?".Add(this._configuration.ToJsonNullIgnore()));
                                }
                                stateList = new FsDbHealthStateList();
                            }

                            // Logger.Debug("GetAllFsDbHealthStateList:" + stateList.Count);
                            return stateList;
                        },
                    this.GetType().FullName,
                    this._configuration.CacheRepoTime);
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
                        stateList = filters.Aggregate(stateList, (current, filter) => current.Filter(filter));

                        //replace
                        if (!stateList.Any())
                        {
                            if (this.isDataChanged)
                            {
                                Logger.Warn("FsDbHealthStateFilter No data found?".Add(filters.ToJsonNullIgnore()));
                            }
                        }

                        return stateList;
                    },
                filters.ToJsonNullIgnore(),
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
            return _cacheData.GetOrSet(() => healthStateList.Filter(filter), filter, this._configuration.CacheRepoTime);
        }
    }
}