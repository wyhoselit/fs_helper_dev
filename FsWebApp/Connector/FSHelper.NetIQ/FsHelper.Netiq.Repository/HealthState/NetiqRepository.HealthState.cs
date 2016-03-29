namespace FsHelper.Netiq.Repository
{
    #region

    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository;

    using FsHelper.Netiq.Model;
    using FsHelper.Netiq.Repository.HealthState;
    using FsHelper.Netiq.Repository.Performance;

    #endregion

    public partial class NetiqRepository
    {
        public async Task<NetiqHealthStateDataViews> GetHealthStateDataViewsAsync(
            List<NetiqHealthStateDataFilter> filters)
        {
            var stateDataViews = await GetAllHealthSateDataViewsFromCacheAsync();
            foreach (var filter in filters)
            {
                stateDataViews = stateDataViews.Filter(filter);
            }

            return stateDataViews;
        }

        public async Task<NetiqHealthStateDataViews> GetAllHealthSateDataViewsFromCacheAsync()
        {
            var stateDataViews = new NetiqHealthStateDataViews();
            var perfData = await GetAllPerformanceDataViewsFromCacheAsync();
            
            var updownFilter = new NetiqPerformanceDataFilter() { Units = "up-down" }; //

            stateDataViews.AddRange(perfData.Filter(updownFilter).ToNetiqHealthStateDataViews());
            var pingMachine = new NetiqPerformanceDataFilter(){ModLegend = "pingmachine !response"};
            stateDataViews.AddRange( perfData.Filter(pingMachine).ToPingNetiqHealthStateDataViews());
            var urlCheck = new NetiqPerformanceDataFilter() { ModLegend = "'Availability for URL'" };
            var urldata = perfData.Filter(urlCheck);

            return stateDataViews;
        }

        public NetiqHealthStateDataViews GetHealthStateDataView()
        {
            return GetHealthStateDataViews(new NetiqHealthStateDataFilter());
        }

        public NetiqHealthStateDataViews GetHealthStateDataViews(NetiqHealthStateDataFilter filter)
        {
            return GetHealthStateDataViews(new List<NetiqHealthStateDataFilter>(){filter});
        }

        public NetiqHealthStateDataViews GetHealthStateDataViews(List<NetiqHealthStateDataFilter> filters)
            {
                return _cacheData.GetOrSet(
                    () =>
                    {
                        var asyncData = AsyncHelper.RunSync<NetiqHealthStateDataViews>(
                            () => this.GetHealthStateDataViewsAsync(filters));
                        return asyncData;
                    },
                    this.GetType().FullName + filters.ToJsonNullIgnore()
                        + _netiqConfiguration.NetiqDb.ToSqlConnectionString(),
                        _cacheTimeSpan);

            }
    }
}