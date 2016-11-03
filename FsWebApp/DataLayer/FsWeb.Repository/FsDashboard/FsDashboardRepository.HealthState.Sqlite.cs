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

        public async Task<FsDbHealthStateList> GetFsDbHealthStateAsync()
        {
            return await _cacheData.GetAsync(
                async () =>
                {
                    try
                    {
                        var allHealthState = new FsDbHealthStateList();

                        var scomHealthState =  GetAllScomHealthStateAsync();

                       await Task.WhenAll(scomHealthState);

                        allHealthState.AddRange(scomHealthState.Result);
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
                TimeSpan.FromSeconds(10)
                ) ?? _lastFsDbHealthStateList;
        }

        public async Task UpdateFsDbHealthStateAsync()
        {
            var scomTask =  UpdateAllScomHealthStateAsync();

            await Task.WhenAll(scomTask);

        }
    }
}