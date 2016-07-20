using System.Collections.Generic;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository.FsDashboard.Performance;

namespace FsWeb.Repository
{
    #region

    

    #endregion

    public partial class FsDashboardRepository
    {
        public TopNPerfAnalysisView GetTopNPerformanceAnalysisView()
        {
            var perfList = _dashboardEngine.GetAllFsDbPerformanceList;
            return perfList.ToTopNPerfAnalysisView();
        }

        public TopNPerfAnalysisView GetTopNPerformanceAnalysisView(FsDbPerformanceFilter filter)
        {
            var perfList = _dashboardEngine.FsDbPerformanceFilter(filter);
            return perfList.ToTopNPerfAnalysisView();
        }

        public TopNPerfAnalysisView GetTopNPerformanceAnalysisView(List<FsDbPerformanceFilter> filters)
        {
            var perfList = _dashboardEngine.FsDbPerformanceFilter(filters);
            return perfList.ToTopNPerfAnalysisView();
        }

        public List<FsPerformanceView> GetFsPerformanceViews()
        {
            return _dashboardEngine.GetAllFsDbPerformanceList.ToFsPerformanceViews();
        }

        public List<FsPerformanceView> GetFsPerformanceViews(FsDbPerformanceFilter filter)
        {
            return _dashboardEngine.FsDbPerformanceFilter(filter).ToFsPerformanceViews();
        }

        public List<FsPerformanceView> GetFsPerformanceViews(List<FsDbPerformanceFilter> filters)
        {
            return _dashboardEngine.FsDbPerformanceFilter(filters).ToFsPerformanceViews();
        }
    }
}