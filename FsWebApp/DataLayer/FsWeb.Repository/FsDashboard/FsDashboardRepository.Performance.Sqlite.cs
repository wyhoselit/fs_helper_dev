using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
                    try
                    {
                        var allPerformance = new FsDbPerformanceList();

                        var scomPerformance = GetAllScomPerformanceAsync();

                        await Task.WhenAll(scomPerformance);

                        allPerformance.AddRange(scomPerformance.Result);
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
                TimeSpan.FromSeconds(10)
                ) ?? _lastFsDbPerformanceList;
        }

        public async Task UpdateFsDbPerformanceAsync()
        {
            //call @ UpdateCache();
            var scomTask = UpdateAllScomPerformanceAsync();

           await Task.WhenAll(scomTask);

        }

    }
}
