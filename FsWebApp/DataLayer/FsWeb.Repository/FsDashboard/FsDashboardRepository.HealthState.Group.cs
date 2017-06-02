using System.Collections.Generic;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository.FsDashboard.HealthState;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        public TopNHealthStateGroupAnalysisView GetTopNHealthStateHostAliasGroupAnalysisView()
        {
            return GetTopNHealthStateHostAliasGroupAnalysisView(new FsDbHealthStateFilter());
        }

        public TopNHealthStateGroupAnalysisView GetTopNHealthStateHostAliasGroupAnalysisView(
            FsDbHealthStateFilter filter)
        {
            return GetTopNHealthStateHostAliasGroupAnalysisView(
                new List<FsDbHealthStateFilter> {filter}
                );
        }

        public TopNHealthStateGroupAnalysisView GetTopNHealthStateHostAliasGroupAnalysisView(
            List<FsDbHealthStateFilter> filters)
        {
            return FsDbHealthStateFilter(filters)
                .ToTopNHealthStateGroupAnalysisView();
        }
    }
}