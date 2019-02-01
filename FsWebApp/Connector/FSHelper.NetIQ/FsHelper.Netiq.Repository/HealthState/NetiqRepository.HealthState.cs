using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsHelper.Netiq.Model;
using FsHelper.Netiq.Repository.HealthState;
using FsHelper.Netiq.Repository.Performance;

namespace FsHelper.Netiq.Repository
{

    #region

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
            return GetHealthStateDataViewsAsync(new List<NetiqHealthStateDataFilter> {filter});
        }

        public Task<NetiqHealthStateDataViews> GetHealthStateDataViewsAsync()
        {
            return GetHealthStateDataViewsAsync(new List<NetiqHealthStateDataFilter>());
        }

        public async Task<NetiqHealthStateDataViews> GetAllHealthSateDataViewsFromCacheAsync()
        {
            var queryTimer = DateRange.StartFrom(DateTime.Now);
            var stateDataViews = new NetiqHealthStateDataViews();
            var perfData = await GetAllPerformanceDataViewsFromCache();
            if (perfData.IsNull())
            {
                queryTimer.End = DateTime.Now;

                _repoOperationStatus.Add(
                    $"{NetiqConfiguration.GetConfigId()}: no Performance data.  [QueryTime:  {queryTimer}]");

                Logger.Info(
                    $"GetAllHealthSateDataViewsFromCacheAsync: Cannot Get data from db: {NetiqConfiguration.GetConfigId()} " +
                    $" [QueryTime:  {queryTimer}]: "
                    + $"outdateSetting: {NetiqConfiguration.OutdateHours} (Unixtime:{NetiqConfiguration.OutdateHours})");
                return stateDataViews;
            }

            //up-down
            stateDataViews.AddRange(
                perfData.Filter(
                    new NetiqPerformanceDataFilter { Units = "up-down"})
                    .ToNetiqHealthStateDataViews()
                );

            //AD_DomainConnectivity
            //Connectivity to domain Force1.Local
            stateDataViews.AddRange(
                perfData.Filter(
                    new NetiqPerformanceDataFilter { Units = "Availability" })
                    .ToNetiqHealthStateDataViews()
                );


            //pingmachine
            stateDataViews.AddRange(
                perfData.Filter(
                    new NetiqPerformanceDataFilter {ModLegend = "pingmachine !response"})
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
            //urlcheck
            stateDataViews.AddRange(
                perfData.Filter(
                    new NetiqPerformanceDataFilter {ModLegend = "Port.*Health urlcheck: !time"})
                    .ToNetiqHealthStateDataViews()
                );
            //porthealth
            //SQL01:1433 Health
            stateDataViews.AddRange(
                perfData.Filter(
                    new NetiqPerformanceDataFilter {ModLegend = @".*:\d+\sHealth"})
                    .ToNetiqHealthStateDataViews()
                );
            //IIS_HealthCheck
            //Service Status -msftpsvc
            stateDataViews.AddRange(
                perfData.Filter(
                    new NetiqPerformanceDataFilter { ModLegend = @"^Service.Status.-" })
                    .ToNetiqHealthStateDataViews()
                );
            //IIS_HealthCheck
            //Site Status -Default Web Site (Site id - 1)
            stateDataViews.AddRange(
                perfData.Filter(
                    new NetiqPerformanceDataFilter { ModLegend = @"^Site.Status.-" })
                    .ToNetiqHealthStateDataViews()
                );
            //SQL_Connectivity
            //SQL Server connectivity @PH88N196
            stateDataViews.AddRange(
                perfData.Filter(
                    new NetiqPerformanceDataFilter { ModLegend = @"^SQL.Server.connectivity.@" })
                    .ToNetiqHealthStateDataViews()
                );
            //AD_DomainConnectivity
            //Connectivity to domain Force1.Local
            stateDataViews.AddRange(
                perfData.Filter(
                    new NetiqPerformanceDataFilter { ModLegend = @"^Connectivity.to.domain" })
                    .ToNetiqHealthStateDataViews()
                );


            queryTimer.End = DateTime.Now;

            _repoOperationStatus.Add(
                $"# of HealthState: {stateDataViews.Count} [QueryTime:  {queryTimer}] \n outDates UnixTime: {NetiqConfiguration.OutdateHours}");
            Logger.Info(
                $"GetAllHealthSateDataViewsFromCacheAsync: {NetiqConfiguration.GetConfigId()}: # of HealthState: {stateDataViews.Count} [QueryTime:  {queryTimer}]:: outDates UnixTime: {NetiqConfiguration.OutdateHours}");
            return stateDataViews;
        }

        public NetiqHealthStateDataViews GetHealthStateDataViews()
        {
            return GetHealthStateDataViews(new List<NetiqHealthStateDataFilter>());
        }

        public NetiqHealthStateDataViews GetHealthStateDataViews(NetiqHealthStateDataFilter filter)
        {
            return GetHealthStateDataViews(new List<NetiqHealthStateDataFilter> {filter});
        }

        public NetiqHealthStateDataViews GetHealthStateDataViews(List<NetiqHealthStateDataFilter> filters)
        {
            return _cacheData.GetAsync(
                async () =>
                {
                    return await GetHealthStateDataViewsAsync(filters);
                    //Logger.DebugFormat("Netiq GetHealthStateDataViews {0} Memory Cache Until: {1} ",
                    //            this.GetType().FullName + filters.ToJsonNullIgnore()
                    //                + _netiqConfiguration.NetiqDb.ToSqlConnectionString(),
                    //        DateTime.Now.Add(_cacheTimeSpan)
                    //        );
                },
                "GetHealthStateDataViews" + filters.ToJsonNullIgnore()
                + NetiqConfiguration.GetConfigId(),
                _cacheTimeSpan).Result;
        }
    }
}