// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDashboardEngine.cs" company="">
//   
// </copyright>
// <summary>
//   The fs dashboard engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsWeb.Repository.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;

    using FsWeb.Repository.Helpers.FsDashboard;

    using FSHelper.Repo.SqLite;

    using global::FsDashboard.Model;

    using log4net;

    #endregion

    /// <summary>
    ///     The fs dashboard engine.
    /// </summary>
    public class FsDashboardEngine
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _cache data.
        /// </summary>
        private static ICache _cacheData = new InMemoryCache();

        private bool isDataChanged;

        /// <summary>
        ///     The _sq lite cache.
        /// </summary>
        private static ISqlLiteCacheRepository _sqLiteCache;

        private IWebAppRepository _webAppRepo;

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
                                Logger.Warn("No data found?".Add(filters.ToJsonNullIgnore()));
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
                                    Logger.Warn("No data found?".Add(this._configuration.ToJsonNullIgnore()));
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

        /// <summary>
        ///     The _configuration.
        /// </summary>
        private readonly DashboardConfiguration _configuration;

        /// <summary>
        ///     Initializes a new instance of the <see cref="FsDashboardEngine" /> class.
        ///     Initializes a new instance of the <see cref="FsDashboardRepository" /> class.
        /// </summary>
        public FsDashboardEngine()
            : this(new WebAppRepository())
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="FsDashboardEngine" /> class.
        ///     Initializes a new instance of the <see cref="FsDashboardRepository" /> class.
        /// </summary>
        /// <param name="configuration">
        ///     The configuration.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// </exception>
        public FsDashboardEngine(IWebAppRepository webAppRepository)
        {
            if (webAppRepository.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("webAppRepository");
            }
            _webAppRepo = webAppRepository;
            this._configuration = webAppRepository.ToDashboardConfiguration();
            this._configuration.PropertyChanged += this._configuration_PropertyChanged;
            _sqLiteCache = new SqlLiteCacheRepository(this._configuration.SQLiteCachePath);
            _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = this._configuration.CacheRepoTime;
        }

        /// <summary>
        ///     The _configuration_ property changed.
        /// </summary>
        /// <param name="sender">
        ///     The sender.
        /// </param>
        /// <param name="e">
        ///     The e.
        /// </param>
        private void _configuration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Match("Cache"))
            {
                // Logger.Debug(this.GetType().FullName + " Configuration Change. Reset SqlLiteRepo.");
                _sqLiteCache = new SqlLiteCacheRepository(this._configuration.SQLiteCachePath);
                _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = this._configuration.CacheRepoTime;
            }
        }

        /// <summary>
        ///     Gets the configuration.
        /// </summary>
        public virtual DashboardConfiguration Configuration
        {
            get
            {
                return this._configuration;
            }
        }
    }
}