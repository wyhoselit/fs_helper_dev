using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;

namespace FsWeb.Repository
{
    public partial interface IFsDashboardRepository
    {
        Task<FsDbAlertList> GetFsDbAlertAsync();
        List<FsAlertView> GetFsAlertViews();

        List<FsAlertView> GetFsAlertViews(FsDbAlertFilter filter);

        List<FsPerformanceView> GetFsAlertViews(List<FsDbAlertFilter> filters);
    }
}
