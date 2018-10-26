using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsHelper.ExtraData.Model;
using FsHelper.ExtraData.Repository;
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

        public List<FsExtraDataView> GetExtraDataView(FsDbPerformanceFilter filter, string fields = null)
        {
            fields = fields ?? "Host";
            return GetFsPerformanceViews(filter)
                .ToFsExtraDataViews(fields.Split(','));
        }
    }
}