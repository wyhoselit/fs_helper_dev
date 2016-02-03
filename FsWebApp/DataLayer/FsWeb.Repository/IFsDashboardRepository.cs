using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FsWeb.Repository
{
    using FsDashboard.Repository.Models;
    using FsDashboard.Repository.Models.ViewModel;

    public interface IFsDashboardRepository
    {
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
