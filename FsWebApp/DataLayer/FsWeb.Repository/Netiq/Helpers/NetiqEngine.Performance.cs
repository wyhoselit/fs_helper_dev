using System.Collections.Generic;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsHelper.Netiq.Model;
using FsHelper.Netiq.Repository;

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
                        return perfData.ToFsDbPerformanceList(_configuration);
                    }
                },
                this.GetType().FullName+ filters.ToJsonNullIgnore(),
                _configuration.CacheDatabaseTime
                );
        }
    }
}