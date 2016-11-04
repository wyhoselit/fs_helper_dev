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
        public async Task<FsDbHealthStateList> GetAllHealthStateAsync()
        {
            return await GetAllHealthStateAsync(new List<NetiqHealthStateDataFilter>());
        }

        public async Task<FsDbHealthStateList> GetAllHealthStateAsync(List<NetiqHealthStateDataFilter> filter)
        {
            var returnData = await _cacheMemory.GetAsync(
                async() =>
                {
                    using (var repo = new NetiqRepository(_configuration))
                    {
                        try
                        {
                            var data = await repo.GetHealthStateDataViewsAsync(filter);
                            

                            var healthState = data?.ToFsDbHealthStateList(_configuration);
                            Logger.DebugFormat("NetiIQ GetAllHealthStateAsync From {0}: # {1} Memory Cache Until: {2}",
                                        _configuration.ConfigId(),
                                        healthState?.Count,
                                        DateTime.Now.Add(_configuration.CacheDatabaseTime));
                            return healthState;
                        }
                        catch (Exception exp)
                        {
                            Logger.Error("NetiIQ GetAllHealthStateAsync Error", exp);
                            return null;
                        }
                    }
                },
                this.GetType().FullName + _configuration.ConfigId() + filter.ToJsonNullIgnore(),
                _configuration.CacheDatabaseTime
                );
            Logger.DebugFormat("NetiIQ GetAllHealthStateAsync From {0}: # {1}",
                _configuration.ConfigId(),
                returnData?.Count);
            return returnData;

        }
    }
}