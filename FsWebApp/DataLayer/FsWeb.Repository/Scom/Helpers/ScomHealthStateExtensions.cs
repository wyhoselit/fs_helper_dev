namespace FsWeb.Repository.Scom.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FsWeb.Models;
    using FsWeb.Repository.Helpers.FsDashboard;

    using FSHelper.Scom.Model;

    using global::FsDashboard.Model;

    using log4net;

    #endregion

    public static class ScomHealthStateExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static FsDbHealthStateList GetDbHealthStateList(
            this ScomConnectorConfiguration config,
            IWebAppRepository webRepo)
        {
            return AsyncHelper.RunSync(() => GetDbHealthStateListAsync(config, webRepo));
        }

        public static async Task<FsDbHealthStateList> GetDbHealthStateListAsync(
            this ScomConnectorConfiguration config,
            IWebAppRepository webAppRepo)
        {
            try
            {
                var dataList = new FsDbHealthStateList();
                if (config.IsComplete)
                {
                    var scomConfig =
                        ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfiguration, ScomConfiguration>(config);
                    var scomEngine = new ScomEngine(scomConfig);
                    //Todo: get filter from webappRepo.

                    var filters = new List<ScomHealthStateDataFilter>();
                    var scomData = await scomEngine.GetAllScomHealthStateAsync(filters);
                    config.LastUpdateTime = DateTime.Now;

                    if (scomData.IsNotNull() && scomData.Any())
                    {
                        config.NumberOfStatus = scomData.Count;
                        config.LastStatusTime = scomData.Max(m => m.ModificationTime);
                        config.NumberOfRetry = 0;
                        config.CanConnect = true;
                        dataList.AddRange(scomData);
                    }
                    else
                    {
                        config.NumberOfStatus = 0;
                        Logger.Warn("Scom GetDbHealthStateListAsync no data:" + config.ConfigId());
                        config.Message = "No Data Return.";
                        config.NumberOfRetry++;
                    }
                }
                else
                {
                    Logger.Info("Scom GetDbHealthStateListAsync Config not Complete:" + config.ConfigId());
                    config.NumberOfStatus = 0;
                    
                    config.CanConnect = false;
                    config.NumberOfRetry++;
                }
                config.LastUpdateTime = DateTime.Now;
                //todo: Crash
                //webAppRepo.SaveScomConnectorConfig(config);

                return dataList;
            }
            catch (Exception exp)
            {
                Logger.Error("GetDbHealthStateListAsync Error."+ config.ConfigId() , exp);
            }
            return null;
        }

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
                              ? scomView.EntityDisplayName
                              : scomView.TopLevelHostDisplayName;
            
            return new FsDbHealthState
                       {
                           Guid = scomView.MonitorId,
                           IsAvailable = scomView.EntityIsAvailable,
                           InMaintenance = scomView.EntityInMaintenanceMode,
                           Group = scomView.GroupDisplayNames,
                           DisplayName = scomView.EntityDisplayName,
                           AlertState = scomView.EntityHealthState.ToAlertState(scomView.MonitorName),
                           FullName = scomView.EntityFullName,
                           MonitorName = scomView.MonitorDisplayName,
                           Description = scomView.MonitorName + ";" + scomView.MonitorDisplayName,
                           Host = topHost,
                           HostAlias = topHost.RegReplace(@"\..*", ""),
                           HostPath = scomView.EntityPath,
                           Value = scomView.EntityHealthState,
                           ModificationTime = scomView.LastModified,
                           SourceConnector = "ScomRepo." + config.ScomDb.GetConfigId()
                       };
        }

        public static AlertState ToAlertState(this int healthState, string monitorname ="")
        {
            if (monitorname.Match("availability|ComputerDown"))
            {
                switch (healthState)
                {
                    case 1:
                    case 2:
                        return AlertState.OnLine;
                    case 3:
                        return AlertState.OffLine;
                    default:
                        return AlertState.Unknown;
                }
            }
            switch (healthState)
            {
                case 0: //Not Monitoring
                    return AlertState.Unknown; 
                case 1:
                    return AlertState.Information;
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