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
        Task UpdateFsDbHealthStateAsync();

        Task<FsDbHealthStateList> GetFsDbHealthStateAsync();

        TopNHealthStateAnalysisView GetTopNHealthStateAnalysisView();

        TopNHealthStateAnalysisView GetTopNHealthStateAnalysisView(FsDbHealthStateFilter filter);

        TopNHealthStateAnalysisView GetTopNHealthStateAnalysisView(List<FsDbHealthStateFilter> filters);

        FsDbHealthStateList GetFsDbHealthStateList();

        FsDbHealthStateList GetFsDbHealthStateList(FsDbHealthStateFilter filter);

        FsDbHealthStateList GetFsDbHealthStateList(List<FsDbHealthStateFilter> filters);

        List<FsHealthStateView> GetFsHealthStateViews();

        List<FsHealthStateView> GetFsHealthStateViews(FsDbHealthStateFilter filters);

        List<FsHealthStateView> GetFsHealthStateViews(List<FsDbHealthStateFilter> filters);
    }
}