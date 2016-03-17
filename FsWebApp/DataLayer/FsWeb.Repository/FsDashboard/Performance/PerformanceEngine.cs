namespace FsWeb.Repository.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FsWeb.Repository.FsDashboard.Performance;
    using FsWeb.Repository.Helpers.FsDashboard;

    using global::FsDashboard.Model;

    using log4net.Repository;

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
                        var perfList = this.GetAllFsDbPerformanceList; // may be null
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
                                Logger.Warn("FsDbPerformanceFilter No data found?".Add(filters.ToJsonNullIgnore()));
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

        public FsDbPerformanceList GetFsDbPerformanceFromAsync()
        {
            try
            {

                return AsyncHelper.RunSync(
                    () => _webAppRepo.GetAllFsDbPerfListFromRepoAsync()
                    );
            }
            catch (Exception exp)
            {
                Logger.Error("Get Performance Async Error.", exp);
                
            }
            return null;
        }
        /// <summary>
        ///     Gets the get all fs db performance list.
        /// </summary>
        public FsDbPerformanceList GetAllFsDbPerformanceList
        {
            get
            {
                this.isDataChanged = false;
                var cacheData = _cacheData.GetOrSet(
                    () =>
                        {
                            // Get From SQLiteCache
                            var perfList = _sqLiteCache.GetOrSet(
                                () =>
                                    {
                                        this.isDataChanged = true;
                                        return GetFsDbPerformanceFromAsync();
                                        //var result = _webAppRepo.GetAllFsDbPerfListFromRepoAsync();
                                        // //http://www.codeguru.com/csharp/.net/net_framework/performing-asynchronous-operations-using-entity-framework.htm
                                        //result.Wait();
                                        //return result.Result;
                                    },
                                this.GetType().FullName,
                                this._configuration.CacheRepoTime);

                            return perfList;
                        },
                    this.GetType().FullName,
                    this._configuration.CacheRepoTime);

                if (cacheData.IsNull())
                {
                    if (this.isDataChanged)
                    {
                        Logger.Warn("GetAllFsDbPerformanceList No data found?".Add(this._configuration.ToJsonNullIgnore()));
                    }
                    return new FsDbPerformanceList();
                }

                return cacheData;
            }
        }
    }
}