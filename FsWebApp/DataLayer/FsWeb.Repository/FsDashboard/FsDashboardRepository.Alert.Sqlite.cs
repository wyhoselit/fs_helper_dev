using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FsDashboard.Model;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        private readonly SemaphoreSlim semaphoreSlimAlert = new SemaphoreSlim(1);
        private FsDbAlertList _lastFsDbAlertList = new FsDbAlertList();

        public async Task<FsDbAlertList> GetFsDbAlertAsync()
        {
            return await _cacheData.GetAsync(
               async () =>
               {
                   try
                   {
                       var allAlertList = new FsDbAlertList();

                       var scomAlert = GetAllScomAlertAsync();
                       //var netiqHealthState = GetAllNetIQHealthStateAsync();
                       //var nagiosHealthState = GetAllNagiosHealthStateAsync();

                       await Task.WhenAll(scomAlert);

                       allAlertList.AddRange(scomAlert.Result);

                       _lastFsDbAlertList = allAlertList;
                       return allAlertList;
                   }
                   catch (Exception exp)
                   {
                       Logger.Error($"GetFsDbAlertAsync: Error", exp);
                   }

                   return null;
               },
               "AllFsDbAlertList",
               TimeSpan.FromSeconds(10)
               ) ?? _lastFsDbAlertList;
        }

        public async Task UpdateFsDbAlertAsync()
        {
            var scomTask = UpdateAllScomAlertAsync();
            Logger.Info($"UpdateFsDbAlertAsync: Server Usage: {new FsDbPerformanceInfo()}");

            Logger.Info($"UpdateFsDbAlertAsync: Cache Count:  {this.GetCacheStatus().Count}");
            await Task.WhenAll(scomTask);

        } 
    }
}
