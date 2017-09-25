using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository.FsDashboard.HealthState;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        public async Task<TopNHealthStateAnalysisView> GetTopNHealthStateAnalysisViewAsync(FsDbHealthStateFilter filter, CancellationToken ct)
        {
            return (await FsDbHealthStateFilterAsync(filter,  ct)).ToTopNStateAnalysisView();
        }

        public async Task<TopNHealthStateAnalysisView> GetTopNHealthStateAnalysisViewAsync(
            List<FsDbHealthStateFilter> filters, CancellationToken ct)
        {
            return (await FsDbHealthStateFilterAsync(filters,  ct)).ToTopNStateAnalysisView();
        }

        public async Task<List<FsHealthStateView>> GetFsHealthStateViewsAsync(CancellationToken ct)
        {
            return await GetFsHealthStateViewsAsync(new FsDbHealthStateFilter(),ct);
        }

        public async Task<List<FsHealthStateView>> GetFsHealthStateViewsAsync(FsDbHealthStateFilter filters, CancellationToken ct)
        {
            return (await FsDbHealthStateFilterAsync(filters, ct)).ToFsHealthStateViews();
        }

        public async Task<List<FsHealthStateView>> GetFsHealthStateViewsAsync(List<FsDbHealthStateFilter> filters, CancellationToken ct)
        {
            return (await FsDbHealthStateFilterAsync(filters, ct)).ToFsHealthStateViews();
        }

        public async Task<FsDbHealthStateList> GetAllFsDbHealthStateListAsync(CancellationToken ct)
        {
            return await GetFsDbHealthStateAsync(ct);
        }

        public async Task<FsDbHealthStateList> FsDbHealthStateFilterAsync(FsDbHealthStateFilter filter, CancellationToken ct)
        {
            return await FsDbHealthStateFilterAsync(new List<FsDbHealthStateFilter> {filter}, ct);
        }

        public async Task<FsDbHealthStateList> FsDbHealthStateFilterAsync(List<FsDbHealthStateFilter> filters, CancellationToken ct)
        {
            //need to reduce memory
            //http://blog.jonathanchannon.com/2013/08/24/async-route-handling-with-nancy/
            //var healthState = await _cacheData.GetAsync(
            //    async () =>
            //    {
                    var stateList = await GetAllFsDbHealthStateListAsync(ct);

                    foreach (var filter in filters)
                        stateList = stateList.Filter(filter);

                    //replace
                    if (stateList.IsNull() || !stateList.Any())
                    {
                        Logger.Warn("FsDbHealthStateFilter: No data found?".Add(filters.ToJsonNullIgnore()));
                    }
                    //Logger.DebugFormat("GetAllFsDbHealthStateList {0} Memory Cache Until: {1} ",
                    //            "FsDbHealthStateFilter." + filters.ToJsonNullIgnore(),
                    //             DateTime.Now.Add(_configuration.CacheRepoTime)
                    //             );

                    return stateList;
            //    },
            //    "FsDbHealthStateFilter." + filters.ToJsonNullIgnore(),
            //    _configuration.CacheWebTime);
            ////ct.ThrowIfCancellationRequested();
            //return healthState;
        }
    }
}