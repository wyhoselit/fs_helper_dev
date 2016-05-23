using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FsDashboard.Model;
using FsHelper.Netiq.Model;
using FsHelper.Netiq.Repository;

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
            using (var repo = new NetiqRepository(_configuration))
            {
                try
                {
                    var data = await repo.GetHealthStateDataViewsAsync(filter);

                    return data?.ToFsDbHealthStateList(_configuration);
                }
                catch (Exception exp)
                {
                    Logger.Error("GetAllScomHealthStateAsync Error", exp);
                    return null;
                }
            }
        }
    }
}