using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsHelper.Netiq.Model;
using FsHelper.Netiq.Repository;
using FsWeb.Repository.Helpers.FsDashboard;

namespace FsWeb.Repository.Netiq.Helpers
{
    public partial class NetiqEngine
    {
        public FsDbPerformanceList GetAllPerformance()
        {
            using (var netiqRepo = new NetiqRepository(_configuration))
            {
                var filters = new List<NetiqPerformanceDataFilter>();
                var perfData = netiqRepo.GetPerformanceDataViews(filters);
                return perfData.ToFsDbPerformanceList(_configuration);
            }
        }

        public FsDbPerformanceList GetAllPerformance(NetiqPerformanceDataFilter filter)
        {
            using (var netiqRepo = new NetiqRepository(_configuration))
            {
                var filters = new List<NetiqPerformanceDataFilter> {filter};
                var perfData = netiqRepo.GetPerformanceDataViews(filters);
                return perfData.ToFsDbPerformanceList(_configuration);
            }
        }

        public FsDbPerformanceList GetAllPerformance(List<NetiqPerformanceDataFilter> filters)
        {
            using (var netiqRepo = new NetiqRepository(_configuration))
            {
                var perfData = netiqRepo.GetPerformanceDataViews(filters);
                return perfData.ToFsDbPerformanceList(_configuration);
            }
        }

        public async Task<FsDbPerformanceList> GetAllPerformanceAsync(List<NetiqPerformanceDataFilter> filters)
        {
            return await _cacheMemory.GetAsync(
                async () =>
                {
                    using (var netiqRepo = new NetiqRepository(_configuration))
                    {
                        var perfData = await netiqRepo.GetPerformanceDataViewsAsync(filters);
                        var dbPerfList = perfData.ToFsDbPerformanceList(_configuration);
                        Logger.DebugFormat("NetiIQ GetAllPerformanceAsync From {0}: # {1} Memory Cache Until: {2}",
                                        _configuration.ConfigId(),
                                        dbPerfList?.Count,
                                        DateTime.Now.Add(_configuration.CacheDatabaseTime));
                        return dbPerfList;
                    }
                },
                GetType().FullName + _configuration.ConfigId() + filters.ToJsonNullIgnore(),
                _configuration.CacheDatabaseTime
                );
        }
    }
}