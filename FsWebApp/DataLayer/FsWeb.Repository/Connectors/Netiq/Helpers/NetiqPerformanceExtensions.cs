using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FsHelper.Netiq.Model;
using FsWeb.Repository.FsDashboard.Performance;
using FsWeb.Repository.Helpers.FsDashboard;
using log4net;

namespace FsWeb.Repository.Connectors.Netiq.Helpers
{
    public static class NetiqPerformanceExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        //public static FsDbPerformanceList GetDbPerformanceList(
        //    this NetiqConnectorConfiguration config,
        //    IWebAppRepository webAppRepo)
        //{
        //    return AsyncHelper.RunSync(() => GetDbPerformanceListAsync(config, webAppRepo));
        //}

        //public static async Task<FsDbPerformanceList> GetDbPerformanceListAsync(
        //    this NetiqConnectorConfiguration config,
        //    IWebAppRepository webAppRepo)
        //{
        //    try
        //    {
        //        var perfList = new FsDbPerformanceList();
        //        if (config.IsComplete)
        //        {
        //            var netiqConfig = config.ToNetiqConfiguration();
        //            var netiqEngine = new NetiqEngine(netiqConfig);
        //            var filters = new List<NetiqPerformanceDataFilter>();
        //            var perfData = await netiqEngine.GetAllPerformanceAsync(filters);
        //            config.LastUpdateTime = DateTime.UtcNow;

        //            if (perfData.IsNotNull() && perfData.Any())
        //            {
        //                config.NumberOfPerformance = perfData.Count;
        //                config.NumberOfRetry = 0;
        //                config.CanConnect = true;
        //                config.LastPerformanceTime = perfData.Max(m => m.ModificationTime);

        //                config.Message = "";
        //                config.ExceptionMessage = "";
        //                webAppRepo.UpdateAllConfigurationInMemory(config);
        //                perfList.AddRange(perfData);

        //                return perfList;
        //            }
        //            else
        //            {
        //                config.NumberOfPerformance = 0;

        //                Logger.Warn("Netiq GetDbPerformanceListAsync no data:" + config.ConfigId());
        //                config.Message = "No Data Return.";
        //                config.NumberOfRetry++;
        //            }
        //        }
        //        else
        //        {
        //            config.NumberOfPerformance = 0;
        //            config.Message = "Configuration Not Complete.";
        //            config.CanConnect = false;
        //            config.NumberOfRetry++;
        //        }


        //    }
        //    catch (Exception exp)
        //    {
        //        config.LastUpdateTime = DateTime.UtcNow;
        //        config.NumberOfPerformance = 0;
        //        config.CanConnect = false;
        //        config.NumberOfRetry++;
        //        config.Message = "Exception: " + exp.Message;
        //        config.ExceptionMessage = exp.Message;

        //        Logger.Error("GetDbPerformanceListAsync Error." + config.ConfigId(), exp);
        //    }
        //    webAppRepo.UpdateAllConfigurationInMemory(config);

        //    return null;
        //}

        public static void ApplyHealthState(this IEnumerable<FsDbPerformance> perf,
            FsDbHealthStateList healthViews)
        {
            var perfData = perf.ToList();

            if (healthViews == null) return;

            //use same hostPath in 
            // public static string GetHost(this string machine, string legend)
            // public static FsDbPerformance ToFsDbPerformance(
            //update Ping for host 
            //foreach (var h in healthViews
            //    .Where(w => w.FullName.Match("PingMachine"))
            //    .GroupBy(g => g.HostAlias)
            //    .Select(g => g
            //        .OrderByDescending(o => o.ModificationTime)
            //        .First())
            //    )
            //{
            //    perfData.Where(w => w.Host == h.HostAlias)
            //        .Select(
            //            p =>
            //            {
            //                p.HealthState = h.HealthState;
            //                return p;
            //            }
            //        ).ToList().ToFsDbPerformanceList();
            //}
            ////todo: url check ???

            //update Same hostPath
            foreach (var h in healthViews
                .GroupBy(g => g.HostPath)
                .Select(s =>
                    s
                        .OrderByDescending(o => o.ModificationTime)
                        .First())
                )
            {
                //Logger.Debug($"ApplyHealthState: {h.key}: {h.health}");

                perfData.Where(w => w.HostPath == h.HostPath)
                    .Select(
                        p =>
                        {
                            p.HealthState = h.HealthState;
                            return p;
                        }
                    ).ToList().ToFsDbPerformanceList();
            }
            //Logger.Debug($"ApplyHealthState: # of {healthViews.Count}");


            //return new FsDbPerformanceList(
            //    from pdv in perfData
            //    let hv =
            //                   healthViews.Where(
            //                       h => h.HostPath == pdv.HostPath)
            //                       .OrderByDescending(o => o.ModificationTime)
            //                       .FirstOrDefault()
            //    select ((Func<FsDbPerformance>)
            //        (
            //            () =>
            //            {

            //                //Todo: debugs remove.
            //                //Logger.Debug($"ApplyHealthState: pdv:{pdv.HostPath} , hv: {hv.HostPath}= {hv.HealthState}");
            //                pdv.HealthState = (hv == null) ? AlertState.Unknown : hv.HealthState;
            //                return pdv;
            //            }
            //            )
            //        )()
            //    );
        }

        //public static IEnumerable<FsDbPerformance> ApplyHealth(this IEnumerable<FsDbPerformance> perf,  
        //    FsDbHealthStateList healthViews)
        //{
        //    //http://stackoverflow.com/questions/12986776/change-some-value-inside-the-listt
        //    if (healthViews == null) return 
        //    foreach (var h in healthViews
        //        .GroupBy(g => g.HostPath)
        //        .Select(s => new { key = s.Key, health = s.ToList() }))
        //    {
        //        var health = h.health.OrderByDescending(o => o.ModificationTime).FirstOrDefault()?.HealthState;

        //        //Logger.Debug($"ApplyHealthState: {h.key}: {health}");
        //        foreach (var fsperf in perf)
        //        {
        //            fsperf.HealthState = health;
        //            yield return fsperf;
        //        }

        //    }
        //}

        public static FsDbPerformanceList ToFsDbPerformanceList(
            this NetiqPerformanceDataViews netiqPerfViews,
            NetiqHealthStateDataViews healthViews,
            NetiqConfiguration config)
        {
            if (netiqPerfViews.IsNull())
            {
                return null;
            }

            var fsPerfView = new FsDbPerformanceList();
            if (netiqPerfViews.Any())
            {
                var perfViews = netiqPerfViews.Select(s => s.ToFsDbPerformance(healthViews, config))
                    .ToList();
                perfViews
                    .ApplyHealthState(healthViews.ToFsDbHealthStateList(config));

                fsPerfView.AddRange(perfViews);
            }
            return fsPerfView;
        }

        public static FsDbPerformance ToFsDbPerformance(
            this NetiqPerformanceDataView view,
            NetiqHealthStateDataViews healthViews,
            NetiqConfiguration config)
        {
            var machineName = view.MachineName.GetHost(view.ModLegend);
            //update performanceView.html
            //var isKsSame = view.ModKSName.Equals(view.RawKSName);
            var isMachineSame = view.MachineName.Equals(machineName);

            var isSernameSame = view.ServerName.Equals(machineName) || view.ServerName.Equals(view.MachineName);
            var hostPath = machineName
                    + (!isMachineSame ? $";{view.MachineName}" : "")
                    + (!isSernameSame ? $";{view.ServerName}" : "");
            //if (view.ModLegend.Match("pingmachine"))
            //{
            //healthstate = "hostPath": "D02403-NDFT-DB4;WIN-6KNPEI7O8LG;WindowsOS:WIN-6KNPEI7O8LG",
            //performance =  "hostPath": "Response Time: D02403-NDFT-DB4;WIN-6KNPEI7O8LG;WindowsOS:WIN-6KNPEI7O8LG",
            //    //"fullName": "WIN-6KNPEI7O8LG;D02403-NDFT-DB4;WindowsOS:WIN-6KNPEI7O8LG;PIng_General_PingMachine[DB] <PingMachine D02403-NDFT-DB4>;",
            //    hostPath = $"{machineName};{view.ServerName}";
            //}

            return new FsDbPerformance
            {
                IntId = view.DataID ?? 0,
                IsAvailable = view.JobStatusView.Match("running"),
                InMaintenance = view.InMaintenanceMode,
                TopGroup = view.Views,
                Group = view.Views,
                DisplayName = machineName
                              + (!isMachineSame ? $";{view.MachineName}" : "")
                              + ";" + view.ModLegend,
                HostAlias = machineName,
                FullName = view.MachineName
                           + (!isMachineSame ? $";{machineName}" : "")
                           + (!isSernameSame
                               ? $";{view.ServerName}"
                               : "")
                    //+ view.ModKSName
                    //+ (!isKsSame
                    //        ? ";" + view.RawKSName
                    //        : "")
                           + ";" + view.KSLegend
                           + ";" + view.Units
                //+ ";" + view.ModLegend
                ,
                MonitorName = view.KSLegend,
                Description = "",
                Host = machineName + (!isMachineSame ? $";{view.MachineName}" : ""),
                HostPath = hostPath,
                Unit = view.Units,
                Value = view.LastVal ?? -1,
                ObjectName = $"{view.ObjectName};{view.ModLegend}",
                FsKey = machineName
                + (!isMachineSame ? $";{view.MachineName}" : "")
                + (!isSernameSame ? $";{view.ServerName}" : "")
                + $"@{view.ModLegend}",
                ModificationTime = view.ModificationTime,
                UpdateTime = DateTime.Now,
                SourceConnector = "NetIQRepo." + config.NetiqDb.GetConfigId()
            };
            //            {
            //    "dataID": 10,
            //    "jobID": 34,
            //    "jobStatus": 1107296769,
            //    "jobStatusView": "Running",
            //    "jobLastRunTime": "2014-12-30T03:05:05Z",
            //    "rawKSName": "2115:AMHealth_CCComponentsHealth",
            //    "modKSName": "AMHealth_CCComponentsHealth",
            //    "modLegend": "Utilised Database space for Database NQCCDB",
            //    "ksLegend": "AMHealth_CCComponentsHealth <Utilised Database space for Database NQCCDB>",
            //    "units": "",
            //    "machineName": "VM88N089",
            //    "serverName": "AppManager Server: VM88N089",
            //    "objectName": "Control Center Database Server (AMCSDB\\ProdDB1)",
            //    "machineObjID": 34,
            //    "objID": 475,
            //    "modificationTime": "2015-04-14T07:12:27Z",
            //    "streamName": "Utilised Database space for Database NQCCDB",
            //    "lastVal": 19.0,
            //    "interval": 1800,
            //    "ptCount": 1504,
            //    "status": 0,
            //    "statAvgVal": 19.162898936170215,
            //    "statMaxVal": 34.0,
            //    "statMinVal": 13.0,
            //    "views": "Master|NT|{VM}",
            //    "inMaintenanceMode": false
            //}
        }
    }
}