using System;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FsHelper.Netiq.Model;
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

        public static FsDbPerformanceList ToFsDbPerformanceList(
            this NetiqPerformanceDataViews netiqPerfViews,
            NetiqConfiguration config)
        {
            if (netiqPerfViews.IsNull())
            {
                return null;
            }

            var fsPerfView = new FsDbPerformanceList();
            if (netiqPerfViews.Any())
            {
                fsPerfView.AddRange(netiqPerfViews.Select(s => s.ToFsDbPerformance(config)));
            }
            return fsPerfView;
        }
        

        public static FsDbPerformance ToFsDbPerformance(
            this NetiqPerformanceDataView perfView,
            NetiqConfiguration config)
        {
            var machineName = perfView.MachineName.GetHost(perfView.ModLegend);
            var isSernameSame = perfView.ServerName.Equals(machineName);
            //update performanceView.html
            //var isKsSame = view.ModKSName.Equals(view.RawKSName);
            var isMachineSame = perfView.MachineName.Equals(machineName);

            return new FsDbPerformance
            {
                IntId = perfView.DataID ?? 0,
                IsAvailable = perfView.JobStatusView.Match("running"),
                InMaintenance = perfView.InMaintenanceMode,
                Group = perfView.Views,
                DisplayName = machineName + (!isMachineSame ? $";{perfView.MachineName}" : "") + ";" + perfView.ModLegend,
                HostAlias = machineName,
                FullName = perfView.MachineName
                            + (!isMachineSame ? $";{machineName}" : "")
                            + (!isSernameSame
                               ? $";{perfView.ServerName}" 
                               : "")
                    //+ view.ModKSName
                    //+ (!isKsSame
                    //        ? ";" + view.RawKSName
                    //        : "")
                           + ";" + perfView.KSLegend
                           +";" + perfView.Units,
                MonitorName = perfView.KSLegend,
                Description = "",
                Host = machineName + (!isMachineSame ? $";{perfView.MachineName}" : ""),
                HostPath = machineName + (!isMachineSame ? $";{perfView.MachineName}" : "") + (!isSernameSame ? $";{perfView.ServerName}" : "")
                            ,
                Unit = perfView.Units,
                Value = perfView.LastVal ?? -1,
                ObjectName = perfView.ObjectName,
                ModificationTime = perfView.ModificationTime,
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