using System.Collections.Generic;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository.FsDashboard.ExtraData;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        public List<FsExtraDataView> GetExtraDataView(FsDbHealthStateFilter filter, string fields = null)
        {
            fields = fields ?? "Host";
            return GetFsHealthStateViews(filter)
                .ToFsExtraDataViews(fields.Split(','));
        }

        public List<FsExtraDataView> GetExtraDataView(FsDbHealthStateFilter filter, string[] fields = null)
        {

            return GetFsHealthStateViews(filter)
                .ToFsExtraDataViews(fields);
        }

        public List<FsExtraDataView> GetExtraDataView(FsDbPerformanceFilter filter, string fields = null)
        {
            fields = fields ?? "Host";
            return GetFsPerformanceViews(filter)
                .ToFsExtraDataViews(fields.Split(','));
        }

        public List<FsExtraDataView> GetExtraDataView(FsDbPerformanceFilter filter, string[] fields = null)
        {

            return GetFsPerformanceViews(filter)
                .ToFsExtraDataViews(fields);
        }
    }
}