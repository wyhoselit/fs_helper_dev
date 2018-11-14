using System;
using System.Collections.Generic;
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

        public static string GetTopHostName(this string hostDisplayName, string fullname, string entityDisplayName)
        {
            if (fullname.Match(@"Microsoft\.SystemCenter\."))
            {
                if (fullname.Match("AgentWatchersGroup;")
                    || fullname.Match("WebApplicationTest")
                    || fullname.Match("ManagementService")
                    || fullname.Match("WebApplicationSolutions")
                    || fullname.Match("VirtualMachine:"))
                {
                    //Microsoft.SystemCenter.HealthServiceWatcher:Microsoft.SystemCenter.AgentWatchersGroup;020c4090-e083-cc0d-546b-e83a1f77ccc1
                    //Microsoft.SystemCenter.ManagementService:edfbe8f7-d753-ceca-3878-7e4da5a55bcd
                    //Microsoft.SystemCenter.WebApplicationTest.WebTest:8f1f6b3b-20f4-4d54-96f3-c887d9f8f545
                    //Microsoft.SystemCenter.WebApplicationSolutions.WebTestGroupByLocation:3d487762-903b-c5b8-fa4d-7f6440a9c7d4;00000000-0000-0000-0000-000000000000
                    //Microsoft.SystemCenter.VirtualMachineManager.2012.VirtualMachine:RD-SCVMM.FSRD.Foreshow;6e3e5e39-c519-4877-9a0f-85179761332c
                    
                    return entityDisplayName;
                }
                //Microsoft.SystemCenter.VirtualMachineManager.Network.2012.VPort:rd-hv01.fsrd.foreshow;2bc078df-7fd8-4436-a792-faadb97da993;Intel(R) Ethernet Connection I217-V - Virtual Switch;Microsoft:B60288EB-B800-4C57-AAC6-1C55AFC462AF\667AC442-4799-46DE-825F-886D53114EE8
                //Microsoft.SystemCenter.VirtualMachineManager.Network.2012.VNic:RD - SCVMM.FSRD.Foreshow; 454e4191 - b4f2 - 439f - 9921 - 088c704163d8; Microsoft: 6B60AAE0 - 88D6 - 484B - 8047 - 02E22DC4FA6F\\A936F303 - 305F - 41E6 - 8EAE - 5B6DC90D1EAB
                if (fullname.Match("VirtualMachineManager.Network."))
                {
                    return fullname.RegReplace(".*:(.*);.*", "$1");
                }
                //Microsoft.SystemCenter.VirtualMachineManager.2012.HostGroup:0e3ba228-a059-46be-aa41-2f5cf0f4b96e.RD-SCVMM.FSRD.Foreshow

                //Microsoft.SystemCenter.VirtualMachineManager.2012.VMMInfrastructure:RD-SCVMM.FSRD.Foreshow
                //"Microsoft.SystemCenter.VirtualMachineManager.2012.ManagedResources:RD-SCVMM.FSRD.Foreshow"
                return fullname.RegReplace(".*:", "");
            }

            if (fullname.Match("OpsLogix.IMP.Ping.Target:"))
            {
                //OpsLogix.IMP.Ping.Target:RD-SCOMMS.FSRD.Foreshow;RD-SCOMMS.FSRD.Foreshow;10.2.10.11
                return fullname.RegReplace(".*;", "");
            }
            if (fullname.Match("TCPPortCheck_")
                ||
                fullname.Match("WebApplication_")
                ||
                fullname.Match(@"System\.NetworkManagement\."))
            {
                return entityDisplayName;
            }

            return hostDisplayName;
        }

        public static string GetTopHostName(this ScomHealthStateDataView view)
        {
            return GetTopHostName(
                view.TopLevelHostDisplayName,
                view.EntityFullName,
                view.EntityDisplayName);
        }

        public static string GetDisplayName(this string displayName, string fullname)
        {
            if (fullname.Match("VirtualMachineManager.Network.*.VPort"))
            {
                //Microsoft.SystemCenter.VirtualMachineManager.Network.2012.VPort:rd-hv01.fsrd.foreshow;2bc078df-7fd8-4436-a792-faadb97da993;Intel(R) Ethernet Connection I217-V - Virtual Switch;Microsoft:B60288EB-B800-4C57-AAC6-1C55AFC462AF\667AC442-4799-46DE-825F-886D53114EE8
              return fullname.RegReplace(".*:.*;.*;(.*);.*", "$1");
              
            }
            if (fullname.Match("VirtualMachineManager.Network.*.VNic"))
            {
               //Microsoft.SystemCenter.VirtualMachineManager.Network.2012.VNic:RD-SCVMM.FSRD.Foreshow;454e4191-b4f2-439f-9921-088c704163d8;Microsoft:6B60AAE0-88D6-484B-8047-02E22DC4FA6F\\A936F303-305F-41E6-8EAE-5B6DC90D1EAB
                return fullname.RegReplace(".*:.*;(.*);.*", "$1");
                
            }

            return displayName
                .RegReplace("Microsoft.SystemCenter.", "");
        }

        public static string GetDisplayName(this ScomHealthStateDataView view)
        {
            return GetDisplayName(view.EntityDisplayName, view.EntityFullName);
        }

        public static string GetDescription(this ScomHealthStateDataView view)
        {
            if (view.MonitorName.Match(@"^System\."))
            {
                var clean = new Dictionary<string, string>();
                clean[":.*"] = $":{view.MonitorDisplayName}";
                clean["OpsLogix.IMP."] = "";

                clean["Microsoft."] = "";
                clean["SystemCenter."] = "";
                clean["Windows.Server."] = "";
                clean["SQLServer."] = "SQL.";
                clean["Windows."] = "";
                clean["System.NetworkManagement."] = "";
                clean["Veeam.Virt.Extensions."] = "";
                clean["InternetInformationServices."] = "IIS.";

                clean["TCPPortCheck_.*:"] = "TCPPortCheck_";
                clean["ProcessMonitoring_.*:"] = "ProcessMonitoring_";
                return view.EntityFullName
                    .MultipleReplace(clean);
            }
            return view.RuleDisplayName;
        }

        public static FsDbHealthState ToFsDbHealthState(this ScomHealthStateDataView scomView, ScomConfiguration config)
        {
            var topHost = scomView.GetTopHostName();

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
                DisplayName = scomView.GetDisplayName(),
                Description =
                    scomView.GetDescription() +
                    (topHost.Equals(scomView.TopLevelHostDisplayName) ? "" : $"@{scomView.TopLevelHostDisplayName}"),
                Guid = scomView.MonitorId,
                IsAvailable = scomView.EntityIsAvailable,
                InMaintenance = scomView.EntityInMaintenanceMode,
                Group = scomView.GroupDisplayNames,
                TopGroup = scomView.TopGroupDisplayNames,
                HealthState = scomView.EntityHealthState.ToHealthState(scomView.MonitorName),
                AlertState = scomView.EntityHealthState.ToHealthState(scomView.MonitorName),
                FullName = scomView.EntityFullName,
                MonitorName = scomView.MonitorDisplayName
                              + ";" + scomView.RuleDisplayName,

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