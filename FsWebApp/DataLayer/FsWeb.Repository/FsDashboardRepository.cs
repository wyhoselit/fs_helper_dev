namespace FsWeb.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Reflection;

    using Foreshow.Helper;

    using FsDashboard.Repository.Models;
    using FsDashboard.Repository.Models.ViewModel;

    using FsWeb.Models;
    using FsWeb.Repository.Helpers;
    using FsWeb.Repository.Helpers.FsDashboard;

    using log4net;

    #endregion

    public class FsDashboardRepository : IFsDashboardRepository
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private static IWebAppRepository _webAppRepo;

        private FsDashboardEngine _dashboardEngine;

        private static Dictionary<string, string> _fsdbConfig; 

        public FsDashboardRepository(IWebAppRepository webAppRepo)
        {
            if (webAppRepo.IsNull())
            {
                throw new ArgumentNullException("configuration null?");
            }
            _webAppRepo = webAppRepo;
            _dashboardEngine = new FsDashboardEngine(_webAppRepo);
            _fsdbConfig = _webAppRepo.GetFsDashboardConfig();
        }

       
        public TopNHealthStateAnalysisView GetTopNHealthStateAnalysisView()
        {
            return this.GetTopNHealthStateAnalysisView(new FsDbHealthStateFilter());
        }

        public TopNHealthStateAnalysisView GetTopNHealthStateAnalysisView(FsDbHealthStateFilter filter)
        {
            var healthstateList = _dashboardEngine.FsDbHealthStateFilter(filter);
            return healthstateList.ToTopNStateAnalysisView();
        }

        public TopNHealthStateAnalysisView GetTopNHealthStateAnalysisView(List<FsDbHealthStateFilter> filters)
        {
            var healthstateList = _dashboardEngine.FsDbHealthStateFilter(filters);
            
            return healthstateList.ToTopNStateAnalysisView();
        }

        public FsDbHealthStateList GetFsDbHealthStateList()
        {
            return this.GetFsDbHealthStateList(new FsDbHealthStateFilter());
        }

        public FsDbHealthStateList GetFsDbHealthStateList(FsDbHealthStateFilter filter)
        {
            return _dashboardEngine.FsDbHealthStateFilter(filter);
        }

        public FsDbHealthStateList GetFsDbHealthStateList(List<FsDbHealthStateFilter> filters)
        {
            return _dashboardEngine.FsDbHealthStateFilter(filters);
        }

        public List<FsHealthStateView> GetFsHealthStateViews()
        {
            return this.GetFsHealthStateViews(new FsDbHealthStateFilter());
        }

        public List<FsHealthStateView> GetFsHealthStateViews(FsDbHealthStateFilter filter)
        {
            return _dashboardEngine.FsDbHealthStateFilter(filter).ToFsHealthStateViews();
        }

        public List<FsHealthStateView> GetFsHealthStateViews(List<FsDbHealthStateFilter> filters)
        {
            return _dashboardEngine.FsDbHealthStateFilter(filters).ToFsHealthStateViews();
        }

        public static Dictionary<string, string> FsDbConfig
        {
            get
            {
                return _fsdbConfig;
            }
        } 
    }
}