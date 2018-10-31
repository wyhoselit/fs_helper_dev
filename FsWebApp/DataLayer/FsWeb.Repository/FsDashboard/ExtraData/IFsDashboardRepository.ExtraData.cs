using System.Collections.Generic;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsHelper.ExtraData.Model;

namespace FsWeb.Repository
{
    public partial interface IFsDashboardRepository
    {
        List<FsExtraDataView> GetExtraDataView(FsDbHealthStateFilter filter, string fields ="");
        List<FsExtraDataView> GetExtraDataView(FsDbHealthStateFilter filter, string[] fields = null);
        List<FsExtraDataView> GetExtraDataView(FsDbPerformanceFilter filter, string fields = "");
        List<FsExtraDataView> GetExtraDataView(FsDbPerformanceFilter filter, string[] fields = null);
    }
}