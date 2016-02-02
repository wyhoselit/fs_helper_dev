// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDashboardRepository.cs" company="">
//   
// </copyright>
// <summary>
//   The fs dashboard repository.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace FsDashboard.Repository
{
    #region

    using System;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository;

    using FsDashboard.Repository.Helper;

    using log4net;
    using System.Collections.Generic;

    using FsDashboard.Repository.Helper.FsDashboard;
    using FsDashboard.Repository.Models;
    using FsDashboard.Repository.Models.ViewModel;

    #endregion

    /// <summary>
    ///     The fs dashboard repository.
    /// </summary>
    public class FsDashboardRepository : IFsDashboardRepository
    {
        /// <summary>
        ///     The _cache data.
        /// </summary>
        private static ICache _cacheData = new InMemoryCache();

        /// <summary>
        ///     The fs dashboard engine.
        /// </summary>
        private FsDashboardEngine fsDashboardEngine;

        /// <summary>
        /// The get dashboard data item.
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <returns>
        /// The <see cref="StatusDataItem"/>.
        /// </returns>
        public StatusDataItem GetDashboardDataItem(string query)
        {
            
            if (query.GetFsDbProperty()
                .GetFileNameWithoutExtension()
                .Equals("Title", StringComparison.OrdinalIgnoreCase))
            {
                var dashboardQuery = new FsDashboardQuery(query);
                var filter = dashboardQuery.FsDashboardFilter<FsDbHealthStateFilter>();
                if (!filter.Title.IsEmpty())
                {
                    return new StatusDataItem() { Value = filter.Title };
                }
            }

            //Logger.Debug("GetDashboardDataItem: " + query);
            switch (query.GetController())
            {
                case DashboardController.HealthState:
                    if (query.Match(@"\/TopNStateView\/"))
                    {
                        return this.GetTopNHealthStateAnalysisViewStatusItem(query);
                    }

                    if (query.Match(@"\/TopNStateGroupView\/"))
                    {
                        return this.GetTopNHealthStateGroupAnalysisViewStatusItem(query);
                    }

                    break;
                case DashboardController.Performance:
                    if (query.Match(@"\/TStarTelPerf\/"))
                    {
                        return this.GetTStarTelPerfItem(query);
                    }

                    break;

                case DashboardController.Alert:
                    break;
            }

            return null;

            // todo: use routing.
        }

        private StatusDataItem GetTStarTelPerfItem(string query)
        {
            var dashboardQuery = new FsDashboardQuery(query);

            var filter = dashboardQuery.FsDashboardFilter<FsDbPerformanceFilter>();

            var perfViews = GetPerformanceViews(filter);
            
            var thisVal = perfViews.GetTStartTelDataItem(dashboardQuery);

            // Logger.Debug("Repo Get [" + query + "] = " + thisVal);
            return thisVal; 
            

        }



        /// <summary>
        /// The get top n health state group analysis view status item.
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <returns>
        /// The <see cref="StatusDataItem"/>.
        /// </returns>
        public StatusDataItem GetTopNHealthStateGroupAnalysisViewStatusItem(string query)
        {
            var dashboardQuery = new FsDashboardQuery(query);

            var filter = dashboardQuery.FsDashboardFilter<FsDbHealthStateFilter>();

            var stateAnalysis = GetTopNHealthStateGroupAnalysisView(filter);
            stateAnalysis.Title = filter.Title;
            var thisVal = stateAnalysis.GetStatusDataItem(dashboardQuery);

            // Logger.Debug("Repo Get [" + query + "] = " + thisVal);
            return thisVal;
        }

        /// <summary>
        /// The get top n health state group analysis view.
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <returns>
        /// The <see cref="TopNHealthStateGroupAnalysisView"/>.
        /// </returns>
        public TopNHealthStateGroupAnalysisView GetTopNHealthStateGroupAnalysisView(string query)
        {
            var dashboardQuery = new FsDashboardQuery(query);

            var filter = dashboardQuery.FsDashboardFilter<FsDbHealthStateFilter>();

            return GetTopNHealthStateGroupAnalysisView(filter);
        }

        /// <summary>
        /// The get top n health state group analysis view.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="TopNHealthStateGroupAnalysisView"/>.
        /// </returns>
        public TopNHealthStateGroupAnalysisView GetTopNHealthStateGroupAnalysisView(FsDbHealthStateFilter filter)
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                        var stateList =
                            fsDashboardEngine.FsDbHealthStateFilter(filter)
                                .ToTopNHealthStateGroupAnalysisView(_configuration);
                        if (stateList.FsGroupByViews.IsNotNull())
                        {
                            //Logger.Debug("Filtered State: ".Add(stateList.FsGroupByViews.Count,
                            //    filter.ToJsonNullIgnore()));
                        }
                        else
                        {
                            Logger.Warn("No Data?".Add(filter.ToJsonNullIgnore(), _configuration));
                        }

                        return stateList;
                    }, 
                filter, 
                _configuration.CacheRepoTime);
        }

        /// <summary>
        /// The get top n health state analysis view status item.
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <returns>
        /// The <see cref="StatusDataItem"/>.
        /// </returns>
        public StatusDataItem GetTopNHealthStateAnalysisViewStatusItem(string query)
        {
            var dashboardQuery = new FsDashboardQuery(query);
            
            var filter = dashboardQuery.FsDashboardFilter<FsDbHealthStateFilter>();
            var stateAnalysis = this.GetTopNHealthStateAnalysisView(filter);

            // Logger.Debug("Filter Count:" + stateAnalysis.HealthStateView.Count);
            stateAnalysis.Title = filter.Title;
            var thisVal = stateAnalysis.GetStatusDataItem(dashboardQuery);

            // Logger.Debug("Repo Get [" + query + "] = " + thisVal);
            return thisVal;
        }



        public List<FsPerformanceView> GetPerformanceViews(string query)
        {
            var dashboardQuery = new FsDashboardQuery(query);
            var filter = dashboardQuery.FsDashboardFilter<FsDbPerformanceFilter>();
            return GetPerformanceViews(filter);
        }

        public List<FsPerformanceView> GetPerformanceViews(FsDbPerformanceFilter filter)
        {
            return _cacheData.GetOrSet(
                    () =>
                    {
                        
                        var perfFilter =
                            fsDashboardEngine.FsDbPerformanceFilter(filter).ToFsPerformanceViews(_configuration);

                        if (perfFilter.IsNotNull())
                        {
                            //Logger.Debug("Filtered Perf: ".Add(perfFilter.Count,
                            //            filter.ToJsonNullIgnore()));
                        }
                        else
                        {
                            Logger.Warn("No Data?".Add(filter.ToJsonNullIgnore(), _configuration));
                        }

                        return perfFilter;
                    },
                    this.GetType().FullName + filter,
                    _configuration.CacheRepoTime);
        }

        /// <summary>
        /// The get top n health state analysis view.
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <returns>
        /// The <see cref="TopNHealthStateAnalysisView"/>.
        /// </returns>
        public TopNPerfAnalysisView GetTopNPerfAnalysisView(string query)
        {
            var dashboardQuery = new FsDashboardQuery(query);

            var filter = dashboardQuery.FsDashboardFilter<FsDbPerformanceFilter>();

            return GetTopNPerfAnalysisView(filter);
        }

        /// <summary>
        /// The get health state analysis view.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="TopNHealthStateAnalysisView"/>.
        /// </returns>
        public TopNPerfAnalysisView GetTopNPerfAnalysisView(FsDbPerformanceFilter filter)
        {
            return _cacheData.GetOrSet(
                () =>
                {
                    var perfFilter =
                        fsDashboardEngine.FsDbPerformanceFilter(filter).ToTopNPerfAnalysisView(_configuration);

                    if (perfFilter.HealthStateView.IsNotNull())
                    {
                        //Logger.Debug("Filtered State: ".Add(perfFilter.HealthStateView.Count,
                        //            filter.ToJsonNullIgnore()));
                    }
                    else
                    {
                        Logger.Warn("No Data?".Add(filter.ToJsonNullIgnore(), _configuration));
                    }

                    return perfFilter;
                },
                filter,
                _configuration.CacheRepoTime);
        }


        /// <summary>
        /// The get top n health state analysis view.
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <returns>
        /// The <see cref="TopNHealthStateAnalysisView"/>.
        /// </returns>
        public TopNHealthStateAnalysisView GetTopNHealthStateAnalysisView(string query)
        {
            var dashboardQuery = new FsDashboardQuery(query);

            var filter = dashboardQuery.FsDashboardFilter<FsDbHealthStateFilter>();

            return GetTopNHealthStateAnalysisView(filter);
        }

        /// <summary>
        /// The get health state analysis view.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="TopNHealthStateAnalysisView"/>.
        /// </returns>
        public TopNHealthStateAnalysisView GetTopNHealthStateAnalysisView(FsDbHealthStateFilter filter)
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                        var stateFilter =
                            fsDashboardEngine.FsDbHealthStateFilter(filter).ToTopNStateAnalysisView(_configuration);

                        if (stateFilter.HealthStateView.IsNotNull())
                        {
                            //Logger.Debug("Filtered State: ".Add(stateFilter.HealthStateView.Count,
                            //            filter.ToJsonNullIgnore()));
                        }
                        else
                        {
                            Logger.Warn("No Data?".Add(filter.ToJsonNullIgnore(), _configuration));
                        }

                        return stateFilter;
                    }, 
                filter, 
                _configuration.CacheRepoTime);
        }

        /// <summary>
        ///     Gets the get all fs db health state list.
        /// </summary>
        public FsDbHealthStateList GetAllFsDbHealthStateList
        {
            get
            {
                return fsDashboardEngine.GetAllFsDbHealthStateList;
            }
        }

        /// <summary>
        ///     Gets the get all fs db performance list.
        /// </summary>
        public FsDbPerformanceList GetAllFsDbPerformanceList
        {
            get
            {
                return fsDashboardEngine.GetAllFsDbPerformanceList;
            }
        }

        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _configuration.
        /// </summary>
        private readonly DashboardConfiguration _configuration;

        /// <summary>
        ///     Initializes a new instance of the <see cref="FsDashboardRepository" /> class.
        /// </summary>
        public FsDashboardRepository()
            : this(new DashboardConfiguration())
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FsDashboardRepository"/> class.
        /// </summary>
        /// <param name="configuration">
        /// The configuration.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// </exception>
        public FsDashboardRepository(DashboardConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("configuration");
            }

            _configuration = configuration;
            this.fsDashboardEngine = new FsDashboardEngine(_configuration);
            
            _configuration.PropertyChanged += _configuration_PropertyChanged;
            _configuration.FsNagiosConfiguration.PropertyChanged += _configuration_PropertyChanged;
        }

        public virtual string AssemblyFileVersion
        {
            get
            {
                return Assembly.GetExecutingAssembly().GetName().Version.ToString();
                //return FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion;
            }
        }
        /// <summary>
        /// The _configuration_ property changed.
        /// </summary>
        /// <param name="sender">
        /// The sender.
        /// </param>
        /// <param name="e">
        /// The e.
        /// </param>
        private void _configuration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            //Logger.Debug(this.GetType().FullName + " Configuration Change. Reset FsDashboardEngine.");
            this.fsDashboardEngine = new FsDashboardEngine(_configuration);
        }

        /// <summary>
        ///     Gets the configuration.
        /// </summary>
        public virtual DashboardConfiguration Configuration
        {
            get
            {
                return _configuration;
            }
        }
    }
}