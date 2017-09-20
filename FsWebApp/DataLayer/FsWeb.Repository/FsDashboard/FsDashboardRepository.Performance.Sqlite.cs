using System;
using System.Linq;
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
                        var netiqPerformance = GetAllNetiqPerformanceAsync();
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
                        if (allPerformance.Any())
                        {
                            Logger.Info($"GetFsDbPerformanceAsync: # of Data: {allPerformance.Count}");
                            _lastFsDbPerformanceList = allPerformance;

                            return allPerformance;
                        }
                        Logger.Warn($"GetFsDbPerformanceAsync: cannot get data?");
                    }
                    catch (Exception exp)
                    {
                        Logger.Error($"GetFsDbPerformanceAsync: Error", exp);
                    }

                    return null;
                },
                "AllFsDbPerformanceList",
                _configuration.CacheWebTime
                //TimeSpan.FromSeconds(10)
                ) ?? _lastFsDbPerformanceList;
        }

        public async Task UpdateFsDbPerformanceAsync()
        {
            //call @ UpdateCache();
            var scomTask = UpdateAllScomPerformanceAsync();
            var netiqTask = UpdateAllNetiqPerformanceAsync();
            var nagiosTask = UpdateAllNagiosPerformanceAsync();
            var sitescopeTask = UpdateAllSitescopePerformanceAsync();
            Logger.Info($"UpdateFsDbPerformanceAsync: Server Usage: {new FsDbPerformanceInfo()}"); Logger.Info($"UpdateFsDbPerformanceAsync: Cache Count:  {this.GetCacheStatus().Count}");

            await Task.WhenAll(scomTask,
                netiqTask,
                nagiosTask,
                sitescopeTask);
        }
    }
}