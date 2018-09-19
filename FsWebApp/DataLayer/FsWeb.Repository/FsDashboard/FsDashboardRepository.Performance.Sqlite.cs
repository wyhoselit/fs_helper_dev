using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        //private FsDbPerformanceList _lastFsDbPerformanceList = new FsDbPerformanceList();
        private static readonly InMemoryCache fsPerfCache = new InMemoryCache("FsPerfCache");

        public async Task<FsDbPerformanceList> GetFsDbPerformanceAsync()
        {
            //reduce memory usage.
            //return await _cacheData.GetAsync(
            //    async () =>
            //    {
            //Logger.Debug($"GetFsDbPerformanceAsync: lastdata:{_lastFsDbPerformanceList.Count}");

            var allPerformance = new FsDbPerformanceList();
            try
            {
                if (fsPerfCache.GetAllRuntimeData.Any())
                {
                    foreach (var perf in fsPerfCache.GetAllRuntimeData)
                    {
                        //Logger.Debug($"GetFsDbPerformanceAsync: add cache={perf.Key}");
                        allPerformance.AddRange(
                            (FsDbPerformanceList) perf.Value.Value
                            );
                    }
                    if (allPerformance.Any())
                    {
                        Logger.Debug($"GetFsDbPerformanceAsync: return cache {allPerformance.Count} from #{fsPerfCache.GetAllRuntimeData.Count}");
                        return allPerformance;
                    }
                    Logger.Warn(
                        $"GetFsDbPerformanceAsync: #{fsPerfCache.GetAllRuntimeData.Count} cache cannot get Performance.");
                }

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
                    //Logger.Info($"GetFsDbPerformanceAsync: # of Data: {allPerformance.Count}");
                    //_lastFsDbPerformanceList = allPerformance;

                    return allPerformance;
                }
                Logger.Warn($"GetFsDbPerformanceAsync: cannot get data?");
            }
            catch (Exception exp)
            {
                Logger.Error($"GetFsDbPerformanceAsync: Error", exp);
            }

            return allPerformance;
            //},
            //"AllFsDbPerformanceList",
            //_configuration.CacheWebTime
            ////TimeSpan.FromSeconds(10)
            //) ?? _lastFsDbPerformanceList;
        }

        public async Task UpdateFsDbPerformanceAsync()
        {
            //call @ UpdateCache();
            var scomTask = UpdateAllScomPerformanceAsync();
            var netiqTask = UpdateAllNetiqPerformanceAsync();
            var nagiosTask = UpdateAllNagiosPerformanceAsync();
            var sitescopeTask = UpdateAllSitescopePerformanceAsync();
            Logger.Info($"UpdateFsDbPerformanceAsync: Server Usage: {new FsDbPerformanceInfo()}");
            Logger.Info($"UpdateFsDbPerformanceAsync: Cache Count:  {GetCacheStatus().Count}");

            await Task.WhenAll(scomTask,
                netiqTask,
                nagiosTask,
                sitescopeTask);
        }
    }
}