namespace FsWeb.Repository
{
    #region

    using System.Collections.Generic;


    using FsWeb.Repository.FsDashboard.HealthState;
    using FsWeb.Repository.Helpers.FsDashboard;

    using global::FsDashboard.Model;
    using global::FsDashboard.Model.ViewModel;

    #endregion

    public partial class FsDashboardRepository
    {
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
    }
}