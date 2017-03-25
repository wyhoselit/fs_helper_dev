using System.Collections.Generic;
using System.Threading.Tasks;
using FsHelper.Netiq.Model;

namespace FsHelper.Netiq.Repository
{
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