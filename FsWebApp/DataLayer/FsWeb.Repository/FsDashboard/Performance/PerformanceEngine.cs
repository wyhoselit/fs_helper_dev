namespace FsWeb.Repository.Helpers
{
    #region

    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper;

    using FsWeb.Repository.FsDashboard.Performance;
    using FsWeb.Repository.Helpers.FsDashboard;

    using global::FsDashboard.Model;

    #endregion

    public partial class FsDashboardEngine
    {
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
                        var perfList = this.GetAllFsDbPerformanceList;

                        foreach (var filter in filters)
                        {
                            perfList = perfList.Filter(filter);
                            perfList.ApplyFormula(filter.Formula);
                        }
                        if (!perfList.Any())
                        {
                            if (this.isDataChanged)
                            {
                                Logger.Warn("No data found?".Add(filters.ToJsonNullIgnore()));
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

        /// <summary>
        ///     Gets the get all fs db performance list.
        /// </summary>
        public FsDbPerformanceList GetAllFsDbPerformanceList
        {
            get
            {
                this.isDataChanged = false;
                return _cacheData.GetOrSet(
                    () =>
                        {
                            // Get From SQLiteCache
                            var perfList = _sqLiteCache.GetOrSet(
                                () =>
                                    {
                                        this.isDataChanged = true;
                                        return this._webAppRepo.GetAllFsDbPerformanceListFromRepo();
                                    },
                                this.GetType().FullName,
                                this._configuration.CacheRepoTime);

                            if (perfList.IsNull() || perfList.Count == 0)
                            {
                                _cacheData = new InMemoryCache();
                                if (this.isDataChanged)
                                {
                                    Logger.Warn("No data found?".Add(this._configuration.ToJsonNullIgnore()));
                                }
                                perfList = new FsDbPerformanceList();
                            }

                            // Logger.Debug("GetAllFsDbHealthStateList:" + stateList.Count);
                            return perfList;
                        },
                    this.GetType().FullName,
                    this._configuration.CacheRepoTime);
            }
        }
    }
}