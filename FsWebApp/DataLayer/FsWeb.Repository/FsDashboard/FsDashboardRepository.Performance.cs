using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository.FsDashboard.Performance;

namespace FsWeb.Repository
{

    #region

    #endregion

    public partial class FsDashboardRepository
    {
        public FsDbPerformanceList GetAllFsDbPerformanceList
        {
            get { return AsyncHelper.RunSync(() => GetFsDbPerformanceAsync()); }
        }

        public TopNPerfAnalysisView GetTopNPerformanceAnalysisView()
        {
            var perfList = GetAllFsDbPerformanceList;
            return perfList.ToTopNPerfAnalysisView();
        }

        public TopNPerfAnalysisView GetTopNPerformanceAnalysisView(FsDbPerformanceFilter filter)
        {
            var perfList = FsDbPerformanceFilter(filter);
            return perfList.ToTopNPerfAnalysisView();
        }

        public TopNPerfAnalysisView GetTopNPerformanceAnalysisView(List<FsDbPerformanceFilter> filters)
        {
            var perfList = FsDbPerformanceFilter(filters);
            return perfList.ToTopNPerfAnalysisView();
        }

        public List<FsPerformanceView> GetFsPerformanceViews()
        {
            return GetAllFsDbPerformanceList.ToFsPerformanceViews();
        }

        public List<FsPerformanceView> GetFsPerformanceViews(FsDbPerformanceFilter filter)
        {
            return FsDbPerformanceFilter(filter).ToFsPerformanceViews();
        }

        public List<FsPerformanceView> GetFsPerformanceViews(List<FsDbPerformanceFilter> filters)
        {
            return FsDbPerformanceFilter(filters).ToFsPerformanceViews();
        }

        public FsDbPerformanceList GetFsPerformanceList()
        {
            return GetAllFsDbPerformanceList;
        }

        public FsDbPerformanceList GetFsPerformanceList(FsDbPerformanceFilter filter)
        {
            return FsDbPerformanceFilter(filter);
        }

        public FsDbPerformanceList GetFsPerformanceList(List<FsDbPerformanceFilter> filters)
        {
            return FsDbPerformanceFilter(filters);
        }

        public FsDbPerformanceList FsDbPerformanceFilter(FsDbPerformanceFilter filter)
        {
            return FsDbPerformanceFilter(new List<FsDbPerformanceFilter> {filter});
        }

        public FsDbPerformanceList FsDbPerformanceFilter(List<FsDbPerformanceFilter> filters)
        {
            return _cacheData.GetOrSet(
                () =>
                {
                    //clone to new. otherwise Applyformula will change all value.
                    var perfList = GetAllFsDbPerformanceList.CreateSerializedCopy();
                    //Logger.Debug($"FsDbPerformanceFilter: GetAllFsDbPerformanceList #{perfList.Count}");

                    if (perfList == null || !perfList.Any())
                    {
                        Logger.Error("FsDbPerformanceFilter: GetAllFsDbPerformanceList No data?");
                        return null;
                    }

                    foreach (var filter in filters)
                    {
                        perfList.ApplyFormula(filter.Formula);
                        perfList = perfList.Filter(filter);
                    }
                    if (!perfList.Any())
                    {
                        Logger.Warn("FsDbPerformanceFilter: No data found?\n" + filters.ToJsonNullIgnore());
                        return null;
                    }

                    return perfList;
                },
                "FsDbPerformanceFilter." + filters.ToJsonNullIgnore(),
                _configuration.CacheWebTime) ?? new FsDbPerformanceList();
        }
    }
}