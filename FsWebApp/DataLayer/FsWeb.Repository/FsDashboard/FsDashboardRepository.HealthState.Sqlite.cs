using System;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper;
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

                        var scomHealthState =  GetAllScomHealthStateAsync(ct);
                        var netiqHealthState = GetAllNetIQHealthStateAsync();
                        var nagiosHealthState = GetAllNagiosHealthStateAsync();

                       await Task.WhenAll(scomHealthState,
                                                    netiqHealthState,
                                                    nagiosHealthState);
                        ct.ThrowIfCancellationRequested();
                        allHealthState.AddRange(scomHealthState.Result);
                        allHealthState.AddRange(netiqHealthState.Result);
                        allHealthState.AddRange(nagiosHealthState.Result);

                        _lastFsDbHealthStateList = allHealthState;
                        return allHealthState;
                    }
                    catch (Exception exp)
                    {
                        Logger.Error($"GetFsDbHealthStateAsync: Error", exp);
                    }

                    return null;
                },
                "AllFsDbHealthStateList",
                _configuration.CacheRepoTime
                //TimeSpan.FromSeconds(10)
                //,ct
                ) ?? _lastFsDbHealthStateList;
        }

        public async Task UpdateFsDbHealthStateAsync()
        {
            await UpdateFsDbHealthStateAsync(new CancellationToken());
        }
        public async Task UpdateFsDbHealthStateAsync(CancellationToken ct)
        {
            try
            {
                var scomTask = UpdateAllScomHealthStateAsync();
                var netiqTask = UpdateAllNetIqHealthStateAsync();
                var nagiosTask = UpdateAllNetIQPerformanceAsync();

                await Task.WhenAll(scomTask,
                    netiqTask,
                    nagiosTask);
                ct.ThrowIfCancellationRequested();
            }
            catch (Exception ex) 
            {
                Logger.Error("UpdateFsDbHealthStateAsync: Error", ex);
            }
           


        }
    }
}