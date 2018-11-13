using System;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Repository.Helpers.FsDashboard;
using FSHelper.Scom.Model;
using log4net;

namespace FsWeb.Repository.Connectors.Scom.Helpers
{

    #region

    #endregion

    public static class ScomHealthStateExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        //public static FsDbHealthStateList GetDbHealthStateList(
        //    this ScomConnectorConfiguration config,
        //    IWebAppRepository webRepo)
        //{
        //    return AsyncHelper.RunSync(() => GetDbHealthStateListAsync(config, webRepo));
        //}
        //[Obsolete("Use GetAllScomHealthState")]
        //public static async Task<FsDbHealthStateList> GetDbHealthStateListAsync(
        //    this ScomConnectorConfiguration config,
        //    IWebAppRepository webAppRepo)
        //{
        //    try
        //    {
        //        var dataList = new FsDbHealthStateList();
        //        if (config.IsComplete)
        //        {
        //            var scomConfig = config.ToScomConfiguration();

        //            var scomEngine = new ScomEngine(scomConfig);
        //            //Todo: get filter from webappRepo.

        //            var filters = new List<ScomHealthStateDataFilter>();
        //            var scomData = await scomEngine.GetAllScomHealthStateAsync(filters);
        //            config.LastUpdateTime = DateTime.UtcNow;

        //            if (scomData.IsNotNull() && scomData.Any())
        //            {
        //                config.NumberOfStatus = scomData.Count;
        //                config.LastStatusTime = scomData.Max(m => m.ModificationTime);
        //                config.NumberOfRetry = 0;
        //                config.CanConnect = true;
        //                config.Message = "";
        //                config.ExceptionMessage = "";
        //                dataList.AddRange(scomData);
        //                webAppRepo.UpdateAllConfigurationInMemory(config);
        //                return dataList;
        //            }
        //            else
        //            {
        //                config.NumberOfStatus = 0;
        //                config.Message = "No Data Return.";
        //                config.NumberOfRetry++;
        //                Logger.Warn("Scom GetDbHealthStateListAsync no data:" + config.ConfigId());

        //            }
        //        }
        //        else
        //        {
        //            Logger.Info("Scom GetDbHealthStateListAsync Config not Complete:" + config.ConfigId());
        //            config.NumberOfStatus = 0;

        //            config.CanConnect = false;
        //            config.NumberOfRetry++;
        //        }

        //    }
        //    catch (Exception exp)
        //    {
        //        config.LastUpdateTime = DateTime.UtcNow;
        //        config.NumberOfStatus = 0;
        //        config.CanConnect = false;
        //        config.NumberOfRetry++;
        //        config.Message = "Exception: " + exp.Message;
        //        config.ExceptionMessage = exp.Message;

        //        Logger.Error("GetDbHealthStateListAsync Error." + config.ConfigId(), exp);
        //    }
        //    webAppRepo.UpdateAllConfigurationInMemory(config);
        //    return null;
        //}

        public static FsDbHealthStateList ToFsDbHealthStateList(
            this ScomHealthStateDataViews scomViews,
            ScomConfiguration config)
        {
            if (scomViews.IsNull())
            {
                return null;
            }
            var dataList = new FsDbHealthStateList();
            if (scomViews.Any())
            {
                dataList.AddRange(scomViews.Select(s => s.ToFsDbHealthState(config)));
            }
            return dataList;
        }

        public static FsDbHealthState ToFsDbHealthState(this ScomHealthStateDataView scomView, ScomConfiguration config)
        {
            var topHost = (scomView.TopLevelHostDisplayName.Match("Microsoft.SystemCenter"))
                ? scomView.EntityFullName.Replace(".*:","")
                : scomView.TopLevelHostDisplayName;
            if (scomView.EntityFullName.Match("OpsLogix.IMP.Ping.Target:"))
            {
                //OpsLogix.IMP.Ping.Target:RD-SCOMMS.FSRD.Foreshow;RD-SCOMMS.FSRD.Foreshow;10.2.10.11
                topHost = scomView.EntityFullName.Replace(".*;", "");
            }
            if (scomView.EntityFullName.Match("TCPPortCheck_")
                ||
                scomView.EntityFullName.Match("WebApplication_")
                ||
                scomView.EntityFullName.Match("System.NetworkManagement."))
            {
                topHost = scomView.EntityDisplayName;
            }
            var mViewUrl = "";
            if (!config.ScomWebUrl.IsEmpty())
                mViewUrl = config.ScomWebUrl + "?DisplayMode=Pivot&ViewType=HealthExplorer&targetId=" +
                           scomView.ManagedEntityId;

            return new FsDbHealthState
            {
                FsKey = $"{scomView.MonitorId}:{config.ScomDb.GetConfigId()}",
                HostAlias =
                    (topHost.Match(@":\/\/") 
                    || topHost.Match(@"\d+\.\d+\.\d+"))
                        ? topHost
                        : topHost.RegReplace(@"\..*", ""),
                DisplayName = scomView.EntityDisplayName,
                Description = scomView.MonitorName.Match(@"^System\.") ?
                                scomView.EntityFullName.RegReplace(":.*", $":{scomView.MonitorDisplayName}")
                                : scomView.RuleDisplayName,

                Guid = scomView.MonitorId,
                IsAvailable = scomView.EntityIsAvailable,
                InMaintenance = scomView.EntityInMaintenanceMode,
                Group = scomView.GroupDisplayNames,
                TopGroup = scomView.TopGroupDisplayNames,
                
                HealthState = scomView.EntityHealthState.ToHealthState(scomView.MonitorName),
                AlertState = scomView.EntityHealthState.ToHealthState(scomView.MonitorName),
                FullName = scomView.EntityFullName,
                MonitorName = scomView.MonitorDisplayName 
                                           + ";"+scomView.RuleDisplayName,
                
                //RawData = scomView.EntityStateContext.XmlToJson(),
                Host = topHost,
                
                HostPath = scomView.EntityPath,
                Value = scomView.EntityHealthState,
                ModificationTime = scomView.LastModified,
                UpdateTime = DateTime.Now,
                SourceConnector = "ScomRepo." + config.ScomDb.GetConfigId(),
                Url = mViewUrl
            };
        }

        public static AlertState ToHealthState(this int healthState, string monitorname = "")
        {
            //if (monitorname.Match("availability|ComputerDown"))
            //{
            //    switch (healthState)
            //    {
            //        case 1:
            //        case 2:
            //            return AlertState.OnLine;
            //        case 3:
            //            return AlertState.OffLine;
            //        default:
            //            return AlertState.Unknown;
            //    }
            //}
            switch (healthState)
            {
                case 0: //Not Monitoring
                    return AlertState.Unknown;
                case 1:
                    return AlertState.OnLine;
                case 2:
                    return AlertState.Warning;
                case 3:
                    return AlertState.Critical;
                default:
                    return AlertState.Unknown;
            }
        }
    }
}