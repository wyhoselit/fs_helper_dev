using System.Threading.Tasks;

namespace FsWeb.Repository
{
    #region

    using System.Collections.Generic;


    using global::FsDashboard.Model;
    using global::FsDashboard.Model.ViewModel;

    #endregion

    public partial interface IFsDashboardRepository
    {
        Task UpdateFsDbPerformanceAsync();

        Task<FsDbPerformanceList> GetFsDbPerformanceAsync();

        TopNPerfAnalysisView GetTopNPerformanceAnalysisView();

        TopNPerfAnalysisView GetTopNPerformanceAnalysisView(FsDbPerformanceFilter filter);

        TopNPerfAnalysisView GetTopNPerformanceAnalysisView(List<FsDbPerformanceFilter> filters);

        List<FsPerformanceView> GetFsPerformanceViews();

        List<FsPerformanceView> GetFsPerformanceViews(FsDbPerformanceFilter filter);

        List<FsPerformanceView> GetFsPerformanceViews(List<FsDbPerformanceFilter> filters);


        FsDbPerformanceList GetFsPerformanceList();

        FsDbPerformanceList GetFsPerformanceList(FsDbPerformanceFilter filter);

        FsDbPerformanceList GetFsPerformanceList(List<FsDbPerformanceFilter> filters);

    }
}