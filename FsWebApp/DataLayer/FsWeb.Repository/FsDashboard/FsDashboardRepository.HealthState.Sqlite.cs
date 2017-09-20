using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FsDashboard.Model;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        private readonly SemaphoreSlim semaphoreSlimHealthState = new SemaphoreSlim(1);
        private FsDbHealthStateList _lastFsDbHealthStateList = new FsDbHealthStateList();

        public async Task<FsDbHealthStateList> GetFsDbHealthStateAsync(CancellationToken ct)
        {
            return await _cacheData.GetAsync(
                async () =>
                {
                    try
                    {
                        var allHealthState = new FsDbHealthStateList();

                        var scomHealthState = GetAllScomHealthStateAsync(ct);
                        var netiqHealthState = GetAllNetIqHealthStateAsync();
                        var nagiosHealthState = GetAllNagiosHealthStateAsync();

                        await Task.WhenAll(scomHealthState,
                            netiqHealthState,
                            nagiosHealthState);
                        //ct.ThrowIfCancellationRequested();
                        allHealthState.AddRange(scomHealthState.Result);
                        allHealthState.AddRange(netiqHealthState.Result);
                        allHealthState.AddRange(nagiosHealthState.Result);
                        if (allHealthState.Any())
                        {
                            Logger.Info($"GetFsDbHealthStateAsync: # of Data: {allHealthState.Count}");
                            _lastFsDbHealthStateList = allHealthState;
                            return allHealthState;
                        }
                        Logger.Warn($"GetFsDbHealthStateAsync: cannot get data?");
                    }
                    catch (Exception exp)
                    {
                        Logger.Error($"GetFsDbHealthStateAsync: Error", exp);
                    }

                    return null;
                },
                "AllFsDbHealthStateList",
                _configuration.CacheWebTime
                //TimeSpan.FromSeconds(10)
                //,ct
                ) ?? _lastFsDbHealthStateList;
        }

        public async Task UpdateFsDbHealthStateAsync(CancellationToken ct)
        {
            try
            {
                var scomTask = UpdateAllScomHealthStateAsync();
                var netiqTask = UpdateAllNetIqHealthStateAsync();
                var nagiosTask = UpdateAllNagiosHealthStateAsync();
                Logger.Info($"UpdateFsDbHealthStateAsync: Server Usage: {new FsDbPerformanceInfo()}");
                Logger.Info($"UpdateFsDbHealthStateAsync: Cache Count:  {this.GetCacheStatus().Count}");

                await Task.WhenAll(scomTask,
                    netiqTask,
                    nagiosTask);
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