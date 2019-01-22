using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        private readonly SemaphoreSlim semaphoreSlimAlert = new SemaphoreSlim(1);
        //private FsDbAlertList _lastFsDbAlertList = new FsDbAlertList();

        private static readonly ICache fsAlertCache = new InMemoryCache("FSAlertCache");

        public async Task<FsDbAlertList> GetFsDbAlertAsync()
        {
            //reduce memory usage.
            //return await _cacheData.GetAsync(
            //   async () =>
            //   {
            var allAlertList = new FsDbAlertList();
            try
            {
                var scomAlert = GetAllScomAlertAsync();
                //var netiqHealthState = GetAllNetIQHealthStateAsync();
                //var nagiosHealthState = GetAllNagiosHealthStateAsync();

                await Task.WhenAll(scomAlert);

                allAlertList.AddRange(scomAlert.Result);
                

                //_lastFsDbAlertList = allAlertList;
                return allAlertList;
            }
            catch (Exception exp)
            {
                Logger.Error($"GetFsDbAlertAsync: Error", exp);
            }

            return allAlertList;
            //},
            //"AllFsDbAlertList",
            //TimeSpan.FromSeconds(10)
            //) ?? _lastFsDbAlertList;
        }

        public async Task UpdateFsDbAlertAsync()
        {
            if (!_webAppRepo.FsModules
                     .Exists(w => w.ModuleName == _webAppRepo.ScomModule && w.IsEnabled))
                return;
            var scomTask = UpdateAllScomAlertAsync();
            Logger.Info($"UpdateFsDbAlertAsync: Server Usage: {new FsDbPerformanceInfo()}");

            Logger.Info($"UpdateFsDbAlertAsync: Cache Count:  {GetCacheStatus().Count}");
            await Task.WhenAll(scomTask);
        }
    }
}
