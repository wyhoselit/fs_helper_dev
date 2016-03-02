using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FsWeb.Repository
{
    using Foreshow.Helper.Model;

    using FsDashboard.Model;
    using FsDashboard.Model.ViewModel;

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

        TopNPerfAnalysisView GetTopNPerformanceAnalysisView();
        TopNPerfAnalysisView GetTopNPerformanceAnalysisView(FsDbPerformanceFilter filter);
        TopNPerfAnalysisView GetTopNPerformanceAnalysisView(List<FsDbPerformanceFilter> filters);

        List<FsPerformanceView> GetFsPerformanceViews();
        List<FsPerformanceView> GetFsPerformanceViews(FsDbPerformanceFilter filter);
        List<FsPerformanceView> GetFsPerformanceViews(List<FsDbPerformanceFilter> filters);

        OperationStatus UpdateCache();
        
        void StartUpdateCache();

        void StopUpdateCache();

    }
}
