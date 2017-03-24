using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Netiq.Repository
{
    using FsHelper.Netiq.Model;

    public partial interface INetiqRepository
    {
        NetiqHealthStateDataViews GetHealthStateDataViews();

        NetiqHealthStateDataViews GetHealthStateDataViews(NetiqHealthStateDataFilter filter);

        NetiqHealthStateDataViews GetHealthStateDataViews(List<NetiqHealthStateDataFilter> filters);


        Task<NetiqHealthStateDataViews> GetHealthStateDataViewsAsync(
            List<NetiqHealthStateDataFilter> filters);

        Task<NetiqHealthStateDataViews> GetHealthStateDataViewsAsync(
            NetiqHealthStateDataFilter filter);
        Task<NetiqHealthStateDataViews> GetHealthStateDataViewsAsync();
        Task<NetiqHealthStateDataViews> GetAllHealthSateDataViewsFromCacheAsync();
    }
}
