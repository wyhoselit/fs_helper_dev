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
            return await _cacheMemory.GetAsync(
                async() =>
                {
                    using (var repo = new NetiqRepository(_configuration))
                    {
                        try
                        {
                            var data = await repo.GetHealthStateDataViewsAsync(filter);

                            return data?.ToFsDbHealthStateList(_configuration);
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

        }
    }
}