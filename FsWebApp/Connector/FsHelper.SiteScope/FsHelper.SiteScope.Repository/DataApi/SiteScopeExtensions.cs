using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsHelper.SiteScope.Model;
using FsHelper.SiteScope.Model.Api;
using FsHelper.SiteScope.Repository.SiteScopeDataApi;
using log4net;

namespace FsHelper.SiteScope.Repository.DataApi
{
    public static class SiteScopeExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static SiteScopeExternalDataAPI ToDataApi(this SiteScopeConfiguration config)
        {
            if (config.IsNull() || !config.IsComplete)
            {
                Logger.WarnFormat("Configuration not Complete.\n {0}",
                    config.ToJson());
                return null;
            }
            var api = new SiteScopeExternalDataAPI
            {
                Url = config.ApiUrl
            };

            return api;
        }

        public static string[] ToSiteScopeQuery(this SiteScopeGetDataQuery dataQuery)
        {
            string[] query =
            {
                (dataQuery.StartTime.DateTimeToUnixTimestamp()*1000).ToString("#"),
                (dataQuery.EndTime.DateTimeToUnixTimestamp()*1000).ToString("#"),
                dataQuery.MonitorType,
                dataQuery.MonitorType2,
                dataQuery.TargetServer,
                dataQuery.TargetServer2,
                dataQuery.Granularity
            };
            return query;
        }

        public static IEnumerable<SiteScopePerformanceDataView> ToPerformanceData(this PerformanceMonitors perfMonitors)
        {
            try
            {
                var perfData = perfMonitors?.Groups?//.AsEnumerable()
                    .SelectMany(g =>
                        g.Monitors.AsEnumerable()
                            .SelectMany(m =>
                                m.Counters.Select(c =>
                                    new SiteScopePerformanceDataView
                                    {
                                        GroupName = g.Name,
                                        MonitorName = m.Name,
                                        MonitorTargetName = m.Target,
                                        MonitorTargetIp = m.TargetIp,
                                        MonitorType = m.Type,
                                        CounterName = c.Name,
                                        Value = c.Value,
                                        UnixTime = m.Time
                                    }
                                    )
                            )
                    );
                return perfData;
            }
            catch (Exception exp)
            {
                Logger.Error("Convert ToPerformanceData Error", exp);
                  return null;

            }
            
        }

    }
}