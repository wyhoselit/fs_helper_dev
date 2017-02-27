using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;

namespace FsWeb.Repository
{
    public partial interface IFsDashboardRepository
    {
        Task UpdateFsDbHealthStateAsync(CancellationToken ct);
        Task<FsDbHealthStateList> GetFsDbHealthStateAsync(CancellationToken ct);
        Task<TopNHealthStateAnalysisView> GetTopNHealthStateAnalysisViewAsync(FsDbHealthStateFilter filter, CancellationToken ct);
        Task<TopNHealthStateAnalysisView> GetTopNHealthStateAnalysisViewAsync(List<FsDbHealthStateFilter> filters, CancellationToken ct);
        Task<List<FsHealthStateView>> GetFsHealthStateViewsAsync(CancellationToken ct);
        Task<List<FsHealthStateView>>  GetFsHealthStateViewsAsync(FsDbHealthStateFilter filters, CancellationToken ct);
        Task<List<FsHealthStateView>> GetFsHealthStateViewsAsync(List<FsDbHealthStateFilter> filters, CancellationToken ct);
    }
}