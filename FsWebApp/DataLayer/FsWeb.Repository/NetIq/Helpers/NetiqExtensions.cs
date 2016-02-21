using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Repository.Netiq.Helpers
{
    using Foreshow.Helper;

    using FsDashboard.Model;

    using FsHelper.Netiq.Model;

    using FsWeb.Repository.Helpers.FsDashboard;

    public static class NetiqExtensions
    {
        public static FsDbPerformanceList ToFsDbPerformanceList(
            this NetiqPerformanceDataViews netiqPerfViews,
            NetiqConfiguration config)
        {
            if(netiqPerfViews.IsNull()) return null;
            
            var fsPerfView = new FsDbPerformanceList();
            if (netiqPerfViews.Any())
            {
                fsPerfView.AddRange(
                    netiqPerfViews.Select(s => s.ToFsDbPerformance(config))
                    );
            }
            return fsPerfView;
        }

        public static FsDbPerformance ToFsDbPerformance(
            this NetiqPerformanceDataView perfView,
            NetiqConfiguration config)
        {
            return new FsDbPerformance
                       {
                           IntId = perfView.DataID,
                           IsAvailable = perfView.JobStatusView.Match("running"),
                           IsMaintenance = perfView.InMaintenanceMode,
                           Group = perfView.Views,
                           DisplayName = perfView.MachineName + ":"+ perfView.ModLegend,
                           //AlertState = perfView.EntityHealthState.ToAlertState(),
                           HostAlias = perfView.MachineName,
                           FullName = perfView.ModKSName
                                                    +"."+perfView.RawKSName
                                                    +"."+perfView.ServerName,
                           MonitorName = perfView.KSLegend,
                           Description = ""
                           ,
                           Host = perfView.MachineName,
                           HostPath = perfView.MachineName +":"+perfView.ServerName,
                           Unit = perfView.Units,
                           Value = perfView.LastVal ?? -1,
                           ObjectName =
                               perfView.ObjectName ,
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
