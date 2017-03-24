using System.Data.Common;
using System.Threading.Tasks;
using Foreshow.Helper.Model;
using FsHelper.Netiq.Model.NetiqDb;

namespace FsHelper.Netiq.Repository
{
    #region

    using System.Collections.Generic;

    using FsHelper.Netiq.Model;

    #endregion

    public partial interface INetiqRepository
    {
        IList<NetiqDbServerObjViews> GetServerObjectViews { get; }
        NetiqPerformanceDataViews GetAllPerformanceDataViewsFromDb { get; }
        NetiqPerformanceDataViews GetPerformanceDataViews();
        NetiqPerformanceDataViews GetPerformanceDataViews(NetiqPerformanceDataFilter filter);
        NetiqPerformanceDataViews GetPerformanceDataViews(List<NetiqPerformanceDataFilter> filters);

        Task<NetiqPerformanceDataViews> GetPerformanceDataViewsAsync(
            List<NetiqPerformanceDataFilter> filters);
    }
}