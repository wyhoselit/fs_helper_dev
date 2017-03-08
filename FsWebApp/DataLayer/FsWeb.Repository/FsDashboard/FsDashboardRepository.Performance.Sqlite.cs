using System;
using System.Threading.Tasks;
using FsDashboard.Model;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        private FsDbPerformanceList _lastFsDbPerformanceList = new FsDbPerformanceList();

        public async Task<FsDbPerformanceList> GetFsDbPerformanceAsync()
        {
            return await _cacheData.GetAsync(
                async () =>
                {
                    //Logger.Debug($"GetFsDbPerformanceAsync: lastdata:{_lastFsDbPerformanceList.Count}");
                    try
                    {
                        var allPerformance = new FsDbPerformanceList();

                        var scomPerformance = GetAllScomPerformanceAsync();
                        var netiqPerformance = GetAllNetIQPerformanceAsync();
                        var nagiosPerformance = GetAllNagiosPerformanceAsync();
                        var siteScopePerformance = GetAllSiteScopePerformanceAsync();

                        await Task.WhenAll(scomPerformance,
							netiqPerformance,
							nagiosPerformance,
							siteScopePerformance);

                        allPerformance.AddRange(scomPerformance.Result);
                        allPerformance.AddRange(netiqPerformance.Result);
						allPerformance.AddRange(nagiosPerformance.Result);
						allPerformance.AddRange(siteScopePerformance.Result);

                        _lastFsDbPerformanceList = allPerformance;

                        return allPerformance;
                    }
                    catch (Exception exp)
                    {
                        Logger.Error($"GetFsDbPerformanceAsync: Error", exp);
                    }

                    return null;
                },
                "AllFsDbPerformanceList",
                _configuration.CacheRepoTime
                //TimeSpan.FromSeconds(10)
                ) ?? _lastFsDbPerformanceList;
        }

        public async Task UpdateFsDbPerformanceAsync()
        {
            //call @ UpdateCache();
            var scomTask = UpdateAllScomPerformanceAsync();
            var netiqTask = UpdateAllNetIQPerformanceAsync();
            var nagiosTask = UpdateAllNagiosPerformanceAsync();
            var sitescopeTask = UpdateAllSitescopePerformanceAsync();
            await Task.WhenAll(scomTask,
											netiqTask,
											nagiosTask,
											sitescopeTask);
        }
    }
}