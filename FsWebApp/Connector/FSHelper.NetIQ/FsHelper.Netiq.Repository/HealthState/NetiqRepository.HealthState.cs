using System;
using FsHelper.Netiq.Repository.Helpers;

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

        public Task<NetiqHealthStateDataViews> GetHealthStateDataViewsAsync(NetiqHealthStateDataFilter filter)
        {
            return GetHealthStateDataViewsAsync(new List<NetiqHealthStateDataFilter>() { filter });
        }

        public Task<NetiqHealthStateDataViews> GetHealthStateDataViewsAsync()
        {
            return GetHealthStateDataViewsAsync(new List<NetiqHealthStateDataFilter>());
        }

        public async Task<NetiqHealthStateDataViews> GetAllHealthSateDataViewsFromCacheAsync()
        {
            var stateDataViews = new NetiqHealthStateDataViews();
            var perfData = await GetAllPerformanceDataViewsFromDbAsync();
            if (perfData.IsNull()) return stateDataViews;

            //up-down
            stateDataViews.AddRange(
                    perfData.Filter(
                        new NetiqPerformanceDataFilter()
                        { Units = "up-down" })
                        .ToNetiqHealthStateDataViews()
                    );

            //pingmachine
            stateDataViews.AddRange(
                    perfData.Filter(
                        new NetiqPerformanceDataFilter()
                        { ModLegend = "pingmachine !response" })
                        .ToNetiqHealthStateDataViews()
                        );

            //Availability.for.URL
            stateDataViews.AddRange(
                perfData.Filter(
                    new NetiqPerformanceDataFilter
                    {
                        ModLegend = "Availability.for.URL"
                    }
                    ).ToNetiqHealthStateDataViews()
                );

            //processdown
            //FS Port Check VM88N210:9998 Health
            stateDataViews.AddRange(
                    perfData.Filter(
                        new NetiqPerformanceDataFilter()
                        { ModLegend = "Port.*Health urlcheck:" })
                        .ToNetiqHealthStateDataViews()
                        );
            //Todo: 
            //porthealth
            //SQL01:1433 Health
            stateDataViews.AddRange(
                   perfData.Filter(
                       new NetiqPerformanceDataFilter()
                       { ModLegend = @".*:\d+\sHealth" })
                       .ToNetiqHealthStateDataViews()
                       );

            return stateDataViews;
        }

        public NetiqHealthStateDataViews GetHealthStateDataView()
        {
            return GetHealthStateDataViews(new NetiqHealthStateDataFilter());
        }

        public NetiqHealthStateDataViews GetHealthStateDataViews()
        {
            return GetHealthStateDataViews(new List<NetiqHealthStateDataFilter>());
        }

        public NetiqHealthStateDataViews GetHealthStateDataViews(NetiqHealthStateDataFilter filter)
        {
            return GetHealthStateDataViews(new List<NetiqHealthStateDataFilter>(){filter});
        }

        public NetiqHealthStateDataViews GetHealthStateDataViews(List<NetiqHealthStateDataFilter> filters)
            {
                return _cacheData.GetAsync(
                   async () =>
                    {
                        return await  GetHealthStateDataViewsAsync(filters);
                        //Logger.DebugFormat("Netiq GetHealthStateDataViews {0} Memory Cache Until: {1} ",
                        //            this.GetType().FullName + filters.ToJsonNullIgnore()
                        //                + _netiqConfiguration.NetiqDb.ToSqlConnectionString(),
                        //        DateTime.Now.Add(_cacheTimeSpan)
                        //        );
                    },
                    "GetHealthStateDataViews" + filters.ToJsonNullIgnore()
                        + _netiqConfiguration.GetConfigId(),
                        _cacheTimeSpan).Result;

            }
    }
}