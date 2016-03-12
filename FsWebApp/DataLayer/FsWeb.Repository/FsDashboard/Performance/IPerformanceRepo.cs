namespace FsWeb.Repository
{
    #region

    using System.Collections.Generic;


    using global::FsDashboard.Model;
    using global::FsDashboard.Model.ViewModel;

    #endregion

    public partial interface IFsDashboardRepository
    {
        TopNPerfAnalysisView GetTopNPerformanceAnalysisView();

        TopNPerfAnalysisView GetTopNPerformanceAnalysisView(FsDbPerformanceFilter filter);

        TopNPerfAnalysisView GetTopNPerformanceAnalysisView(List<FsDbPerformanceFilter> filters);

        List<FsPerformanceView> GetFsPerformanceViews();

        List<FsPerformanceView> GetFsPerformanceViews(FsDbPerformanceFilter filter);

        List<FsPerformanceView> GetFsPerformanceViews(List<FsDbPerformanceFilter> filters);
    }
}