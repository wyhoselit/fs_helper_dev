using System.Collections.Generic;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;

namespace FsWeb.Repository
{
    public partial interface IFsDashboardRepository
    {
        TopNHealthStateGroupAnalysisView GetTopNHealthStateHostAliasGroupAnalysisView();
        TopNHealthStateGroupAnalysisView GetTopNHealthStateHostAliasGroupAnalysisView(FsDbHealthStateFilter filter);

        TopNHealthStateGroupAnalysisView GetTopNHealthStateHostAliasGroupAnalysisView(
            List<FsDbHealthStateFilter> filters);
    }
}