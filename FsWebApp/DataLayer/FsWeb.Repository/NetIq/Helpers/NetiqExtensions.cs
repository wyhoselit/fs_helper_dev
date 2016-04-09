namespace FsWeb.Repository.Netiq.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FsHelper.Netiq.Model;

    using FsWeb.Models;
    using FsWeb.Repository.Helpers.FsDashboard;

    using global::FsDashboard.Model;

    using log4net;

    #endregion

    public static class NetiqExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static string ConfigId(this NetiqConnectorConfiguration config)
        {
            return "{0}{1}{2}".FormatString(
                config.NetiqDbDataSource,
                config.NetiqDbDatabase,
                config.NetiqDbIntegratedSerurity ? "Integrated" : config.NetiqDbUsername);
        }

        public static FsDbHealthStateList GetHealthStateList(
            this NetiqConnectorConfiguration config,
            IWebAppRepository webRepo)
        {
            var healthStateList = new FsDbHealthStateList();
            if (config.IsComplete)
            {
                var netiqConfig =
                    NetiqAutoMapperConfig.Mapper.Map<NetiqConnectorConfiguration, NetiqConfiguration>(config);
                var scomEngine = new NetiqEngine(netiqConfig);
                var filters = new List<NetiqPerformanceDataFilter>();
                //Todo: Get All healthState;
                //healthStateList.AddRange();
            }
            return healthStateList;
        }

        public static FsDbPerformanceList GetDbPerformanceList(
            this NetiqConnectorConfiguration config,
            IWebAppRepository webAppRepo)
        {
            var perfList = new FsDbPerformanceList();
            if (config.IsComplete)
            {
                var netiqConfig =
                    NetiqAutoMapperConfig.Mapper.Map<NetiqConnectorConfiguration, NetiqConfiguration>(config);
                var netiqEngine = new NetiqEngine(netiqConfig);
                var filters = new List<NetiqPerformanceDataFilter>();
                var perfData = netiqEngine.GetAllPerformance(filters);
                if (perfData.IsNotNull() && perfData.Any())
                {
                    perfList.AddRange(perfData);
                }
            }
            return perfList;
        }

        public static async Task<FsDbPerformanceList> GetDbPerformanceListAsync(
            this NetiqConnectorConfiguration config,
            IWebAppRepository webAppRepo)
        {
            var perfList = new FsDbPerformanceList();
            if (config.IsComplete)
            {
                var netiqConfig =
                    NetiqAutoMapperConfig.Mapper.Map<NetiqConnectorConfiguration, NetiqConfiguration>(config);
                var netiqEngine = new NetiqEngine(netiqConfig);
                var filters = new List<NetiqPerformanceDataFilter>();
                var perfData = await netiqEngine.GetAllPerformanceAsync(filters);
                config.NumberOfPerformance = perfData.Count;
                if (perfData.IsNotNull() && perfData.Any())
                {
                    config.NumberOfRetry = 0;
                    perfList.AddRange(perfData);
                }
                else
                {
                    config.NumberOfRetry++;
                }
            }
            else
            {
                config.CanConnect = false;
                config.NumberOfRetry++;
            }
            config.LastUpdateTime = DateTime.Now;
            webAppRepo.SaveNetiqConnectorConfig(config);

            return perfList;
        }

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
            return new FsDbPerformance
                       {
                           IntId = perfView.DataID.Value,
                           IsAvailable = perfView.JobStatusView.Match("running"),
                           InMaintenance = perfView.InMaintenanceMode,
                           Group = perfView.Views,
                           DisplayName = perfView.MachineName + ";" + perfView.ModLegend,
                           //AlertState = perfView.EntityHealthState.ToAlertState(),
                           HostAlias = perfView.MachineName,
                           FullName =
                               perfView.ModKSName + ";" + perfView.RawKSName + ";" + perfView.ServerName,
                           MonitorName = perfView.KSLegend,
                           Description = "",
                           Host = perfView.MachineName,
                           HostPath = perfView.MachineName + ";" + perfView.ServerName,
                           Unit = perfView.Units,
                           Value = perfView.LastVal ?? -1,
                           ObjectName = perfView.ObjectName,
                           ModificationTime = perfView.ModificationTime,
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