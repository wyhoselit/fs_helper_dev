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
    public static class NetiqHealthStateExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        //public static FsDbHealthStateList GetHealthStateList(
        //    this NetiqConnectorConfiguration config,
        //    IWebAppRepository webRepo)
        //{
        //    return AsyncHelper.RunSync(() => GetDbHealthStateListAsync(config, webRepo));
        //}

        //public static async Task<FsDbHealthStateList> GetDbHealthStateListAsync(
        //    this NetiqConnectorConfiguration config,
        //    IWebAppRepository webAppRepo)
        //{
            
        //    try
        //    {
        //        var dataList = new FsDbHealthStateList();
        //        if (config.IsComplete)
        //        {
        //            var netiqConfig = config.ToNetiqConfiguration();
                    
        //            var engine = new NetiqEngine(netiqConfig);
        //            var filters = new List<NetiqHealthStateDataFilter>();

        //            //Todo: get filter from webappRepo.

        //            var data = await engine.GetAllHealthStateAsync(filters);

        //            config.LastUpdateTime = DateTime.UtcNow;

        //            if (data.IsNotNull() && data.Any())
        //            {
        //                config.NumberOfStatus = data.Count;
        //                config.LastStatusTime = data.Max(m => m.ModificationTime);
        //                config.CanConnect = true;
        //                config.NumberOfRetry = 0;
        //                config.Message = "";
        //                config.ExceptionMessage = "";
        //                webAppRepo.UpdateAllConfigurationInMemory(config);

        //                dataList.AddRange(data);
        //                return dataList;
        //            }
        //            else
        //            {
        //                config.NumberOfStatus = 0;
        //                Logger.Warn("Netiq GetDbHealthStateListAsync no data:" + config.ConfigId());
        //                config.Message = "No Data Return.";
        //                config.NumberOfRetry++;
        //            }
        //        }
        //        else
        //        {
        //            Logger.Info("Netiq GetDbHealthStateListAsync Config not Complete:" + config.ConfigId());
        //            config.NumberOfStatus = 0;
        //            config.Message = "Configuration Not Complete.";
        //            config.CanConnect = false;
        //            config.NumberOfRetry++;
        //        }

        //        //ToDo: Crash
        //        //webAppRepo.SaveNetiqConnectorConfig(config);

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
            this NetiqHealthStateDataViews stateViews,
            NetiqConfiguration config)
        {
            if (stateViews.IsNull())
            {
                return null;
            }
            var dataList = new FsDbHealthStateList();
            if (stateViews.Any())
            {
                dataList.AddRange(stateViews.Select(s => s.ToFsDbHealthState(config)));
            }
            return dataList;
        }

        public static FsDbHealthState ToFsDbHealthState(this NetiqHealthStateDataView view, NetiqConfiguration config)
        {
            //var topHost = (view.TopLevelHostDisplayName.Match("Microsoft.SystemCenter"))
            //                  ? view.EntityDisplayName
            //                  : view.TopLevelHostDisplayName;

            var machineName = view.MachineName.GetHost(view.ModLegend);

            var isMachineSame = view.MachineName.Equals(machineName);
            var isSernameSame = view.ServerName.Equals(machineName) || view.ServerName.Equals(view.MachineName);
            //var isKsSame = view.ModKSName.Equals(view.RawKSName);
            return new FsDbHealthState
            {
                IntId = view.DataID ?? 0,
                IsAvailable = view.JobStatusView.Match("running"),
                InMaintenance = view.InMaintenanceMode,
                Group = view.Views,
                DisplayName = machineName 
                            + (!isMachineSame ? $";{view.MachineName}" : "") 
                            + ";" + view.ModLegend,
                HealthState = view.HealthState?.ToHealthState() ?? AlertState.Unknown,
                AlertState = view.HealthState?.ToHealthState() ?? AlertState.Unknown,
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
                           //+ ";" + view.ModLegend

                            ,
                MonitorName = view.KSLegend,
                Description = "",
                Host = machineName + (!isMachineSame ? $";{view.MachineName}" : ""),
                HostPath = machineName 
                +  (!isMachineSame ? $";{view.MachineName}" : "") 
                + (!isSernameSame ? $";{view.ServerName}": "")
                            ,
                Value = view.LastVal ?? -1,
                ModificationTime = view.ModificationTime,
                UpdateTime = DateTime.Now,
                SourceConnector = "NetIQRepo." + config.NetiqDb.GetConfigId()
            };
        }

        public static AlertState ToHealthState(this NetiqState healthState)
        {
            switch (healthState)
            {
                case NetiqState.OffLine:
                    return AlertState.Critical;
                case NetiqState.OnLine:
                    return AlertState.OnLine;
                case NetiqState.Unknown: //Not Monitoring
                default:
                    return AlertState.Unknown;
            }
        }
    }
}