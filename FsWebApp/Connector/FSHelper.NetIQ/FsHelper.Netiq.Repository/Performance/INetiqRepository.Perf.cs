namespace FsHelper.Netiq.Repository
{
    #region

    using System.Collections.Generic;

    using FsHelper.Netiq.Model;

    #endregion

    public partial interface INetiqRepository
    {
        NetiqPerformanceDataViews GetPerformanceDataViews();

        NetiqPerformanceDataViews GetPerformanceDataViews(NetiqPerformanceDataFilter filter);

        NetiqPerformanceDataViews GetPerformanceDataViews(List<NetiqPerformanceDataFilter> filters);

        NetiqPerformanceDataViews GetAllPerformanceDataViewsFromDb { get; }
    }
}