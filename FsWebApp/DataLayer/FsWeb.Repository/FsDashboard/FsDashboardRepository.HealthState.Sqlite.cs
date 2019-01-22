using System;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        private readonly SemaphoreSlim semaphoreSlimHealthState = new SemaphoreSlim(1);
        //private FsDbHealthStateList _lastFsDbHealthStateList = new FsDbHealthStateList();
        private static readonly ICache fsHealthStateCache = new InMemoryCache("FsHealthStateCache");


        public async Task<FsDbHealthStateList> GetFsDbHealthStateAsync(CancellationToken ct)
        {
            //reduce memory cache.
            //return await _cacheData.GetAsync(
            //    async () =>
            //    {
            var allHealthState = new FsDbHealthStateList();
            try
            {
                if (fsHealthStateCache.GetAllRuntimeData.Any())
                {
                    foreach (var healthState in fsHealthStateCache.GetAllRuntimeData)
                    {
                        //Logger.Debug($"GetFsDbHealthStateAsync: add cache={healthState.Key}");
                        allHealthState.AddRange(
                            (FsDbHealthStateList)healthState.Value.Value
                            );
                    }
                    if (allHealthState.Any())
                    {
                        //add extradata.
                        Logger.Debug($"GetFsDbHealthStateAsync: return cache {allHealthState.Count} from #{fsHealthStateCache.GetAllRuntimeData.Count}");
                        return allHealthState;
                    }
                    Logger.Warn(
                        $"GetFsDbHealthStateAsync: #{fsHealthStateCache.GetAllRuntimeData.Count} cache cannot get healthState.");
                }


                var scomHealthState = GetAllScomHealthStateAsync(ct);
                var netiqHealthState = GetAllNetIqHealthStateAsync();
                var nagiosHealthState = GetAllNagiosHealthStateAsync();
                var icingaHealthState = GetAllIcingaHealthStateAsync();
                var zabbixHealthState = GetAllZabbixHealthStateAsync(ct);

                await Task.WhenAll(scomHealthState,
                    netiqHealthState,
                    nagiosHealthState,
                    icingaHealthState,
                    zabbixHealthState);
                //ct.ThrowIfCancellationRequested();
                allHealthState.AddRange(scomHealthState.Result);
                allHealthState.AddRange(netiqHealthState.Result);
                allHealthState.AddRange(nagiosHealthState.Result);
                allHealthState.AddRange(icingaHealthState.Result);
                allHealthState.AddRange(zabbixHealthState.Result);
                if (allHealthState.Any())
                {
                    //Logger.Info($"GetFsDbHealthStateAsync: # of Data: {allHealthState.Count}");
                    //_lastFsDbHealthStateList = allHealthState;
                    return allHealthState;
                }
                Logger.Warn($"GetFsDbHealthStateAsync: cannot get data?");
            }
            catch (Exception exp)
            {
                Logger.Error($"GetFsDbHealthStateAsync: Error", exp);
            }

            return allHealthState;
            //},
            //"AllFsDbHealthStateList",
            //_configuration.CacheWebTime
            ////TimeSpan.FromSeconds(10)
            ////,ct
            //) ?? _lastFsDbHealthStateList;
        }

        public async Task UpdateFsDbHealthStateAsync(CancellationToken ct)
        {
            try
            {
                var scomTask = UpdateAllScomHealthStateAsync();
                var netiqTask = UpdateAllNetIqHealthStateAsync();
                var nagiosTask = UpdateAllNagiosHealthStateAsync();
                var icingaTask = UpdateAllIcingaHealthStateAsync();
                var zabbixTask = UpdateAllZabbixHealthStateAsync();

                Logger.Info($"UpdateFsDbHealthStateAsync: Server Usage: {new FsDbPerformanceInfo()}");
                Logger.Info($"UpdateFsDbHealthStateAsync: Cache Count:  {GetCacheStatus().Count}");

                await Task.WhenAll(scomTask,
                    netiqTask,
                    nagiosTask,
                    icingaTask,
                    zabbixTask);
                //ct.ThrowIfCancellationRequested();
            }
            catch (Exception ex)
            {
                Logger.Error("UpdateFsDbHealthStateAsync: Error", ex);
            }
        }

        public async Task UpdateFsDbHealthStateAsync()
        {
            await UpdateFsDbHealthStateAsync(new CancellationToken());
        }
    }
}