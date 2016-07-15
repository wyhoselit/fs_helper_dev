using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FSHelper.Scom.Model;
using FSHelper.Scom.Repository;
using FSHelper.Scom.Repository.Helper;

namespace FsWeb.Repository.Scom.Helpers
{

    #region

    #endregion

    public partial class ScomEngine
    {
        public FsDbPerformanceList GetAllScomPerformance(List<ScomPerformanceDataFilter> filters)
        {
            using (var scomRepo = new ScomRepository(_configuration))
            {
                var scomPerfData = scomRepo.GetPerformanceDataViews(filters);
                return scomPerfData.ToFsDbPerformanceList(_configuration);
            }
        }

        public async Task<FsDbPerformanceList> GetAllScomPerformanceAsync()
        {
            return await GetAllScomPerformanceAsync(new List<ScomPerformanceDataFilter>());
        }

        public async Task<FsDbPerformanceList> GetAllScomPerformanceAsync(List<ScomPerformanceDataFilter> filters)
        {
            return await _cacheMemory.GetAsync(
                async () =>
                {
                    using (var scomRepo = new ScomRepository(_configuration))
                    {
                        try
                        {
                            var scomPerfData = await scomRepo.GetPerformanceDataViewsAsync(filters);
                            var fsPerf = scomPerfData?.ToFsDbPerformanceList(_configuration);
                            
                            Logger.DebugFormat("GetAllScomPerformanceAsync From {0}: # {1} Memory Cache Until: {2}",
                                        _configuration.GetConfigId(),
                                        fsPerf?.Count,
                                        DateTime.Now.Add(_configuration.CacheDatabaseTime));
                            return fsPerf;

                        }
                        catch (Exception exp)
                        {
                            Logger.Error("GetAllScomPerformanceAsync Error", exp);
                        }
                        return null;
                    }
                },
                GetType().FullName + _configuration.GetConfigId() + filters.ToJsonNullIgnore()
                , _configuration.CacheDatabaseTime
                );
        }

        public FsDbPerformanceList GetAllScomPerformance()
        {
            //return AsyncHelper.RunSync(() => GetAllScomPerformanceAsync())
            using (var scomRepo = new ScomRepository(_configuration))
            {
                var scomPerfData = scomRepo.GetPerformanceDataViews();
                return scomPerfData.ToFsDbPerformanceList(_configuration);
            }
        }

        public FsDbPerformanceList GetAllScomPerformance(ScomPerformanceDataFilter filter)
        {
            using (var scomRepo = new ScomRepository(_configuration))
            {
                var scomPerfData = scomRepo.GetPerformanceDataViews(filter);
                return scomPerfData.ToFsDbPerformanceList(_configuration);
            }
        }
    }
}