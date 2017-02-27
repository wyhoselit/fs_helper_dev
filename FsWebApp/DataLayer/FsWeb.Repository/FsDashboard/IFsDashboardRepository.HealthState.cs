using System.Collections.Generic;
using System.Threading.Tasks;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;

namespace FsWeb.Repository
{
    #region

    

    #endregion

    public partial interface IFsDashboardRepository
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