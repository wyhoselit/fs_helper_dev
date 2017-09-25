using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository.FsDashboard.HealthState;

namespace FsWeb.Repository
{

    #region

    #endregion

    public partial class FsDashboardRepository
    {
        public FsDbHealthStateList GetAllFsDbHealthStateList
        {
            get { return AsyncHelper.RunSync(() => GetFsDbHealthStateAsync(new CancellationToken())); }
        }

        public TopNHealthStateAnalysisView GetTopNHealthStateAnalysisView()
        {
            return GetTopNHealthStateAnalysisView(new FsDbHealthStateFilter());
        }

        public TopNHealthStateAnalysisView GetTopNHealthStateAnalysisView(FsDbHealthStateFilter filter)
        {
            return FsDbHealthStateFilter(filter).ToTopNStateAnalysisView();
        }

        public TopNHealthStateAnalysisView GetTopNHealthStateAnalysisView(List<FsDbHealthStateFilter> filters)
        {
            return FsDbHealthStateFilter(filters).ToTopNStateAnalysisView();
        }

        public FsDbHealthStateList GetFsDbHealthStateList()
        {
            return GetFsDbHealthStateList(new FsDbHealthStateFilter());
        }

        public FsDbHealthStateList GetFsDbHealthStateList(FsDbHealthStateFilter filter)
        {
            return FsDbHealthStateFilter(filter);
        }

        public FsDbHealthStateList GetFsDbHealthStateList(List<FsDbHealthStateFilter> filters)
        {
            return FsDbHealthStateFilter(filters);
        }

        public List<FsHealthStateView> GetFsHealthStateViews()
        {
            return GetFsHealthStateViews(new FsDbHealthStateFilter());
        }

        public List<FsHealthStateView> GetFsHealthStateViews(FsDbHealthStateFilter filter)
        {
            return FsDbHealthStateFilter(filter).ToFsHealthStateViews();
        }

        public List<FsHealthStateView> GetFsHealthStateViews(List<FsDbHealthStateFilter> filters)
        {
            return FsDbHealthStateFilter(filters).ToFsHealthStateViews();
        }

        public FsDbHealthStateList FsDbHealthStateFilter(FsDbHealthStateFilter filter)
        {
            return FsDbHealthStateFilter(new List<FsDbHealthStateFilter> {filter});
        }

        public FsDbHealthStateList FsDbHealthStateFilter(List<FsDbHealthStateFilter> filters)
        {
            //reduce memory usage
            //return _cacheData.GetOrSet(
            //    () =>
            //    {
                    var stateList = GetAllFsDbHealthStateList;
                    if (stateList == null || !stateList.Any())
                    {
                        Logger.Error($"FsDbHealthStateFilter: GetAllFsDbHealthStateList no data?");
                        return null;
                    }
                    foreach (var filter in filters)
                        stateList = stateList.Filter(filter);

                    //replace
                    if (stateList.IsNull() || !stateList.Any())
                    {
                        Logger.Warn("FsDbHealthStateFilter: No data found?".Add(filters.ToJsonNullIgnore()));
                        return new FsDbHealthStateList();
                    }

                    return stateList;
                //},
                //"FsDbHealthStateFilter." + filters.ToJsonNullIgnore(),
                //_configuration.CacheWebTime) ?? new FsDbHealthStateList();
        }
    }
}