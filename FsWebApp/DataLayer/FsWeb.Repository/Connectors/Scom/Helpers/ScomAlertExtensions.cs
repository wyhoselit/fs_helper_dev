using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Repository.Helpers.FsDashboard;
using FSHelper.Scom.Model;
using log4net;

namespace FsWeb.Repository.Connectors.Scom.Helpers
{
    public static class ScomAlertExtensions
    { 

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static FsDbAlertList ToFsDbAlertList(this ScomAlertDataViews scomViews, ScomConfiguration config)
        {
            if (scomViews.IsNull())
            {
                return null;
            }
            var dataList = new FsDbAlertList();
            if (scomViews.Any())
            {


                dataList.AddRange(scomViews.Select(s => s.ToFsDbAlert(config)));
            }
            return dataList;
        }

        public static FsDbAlert ToFsDbAlert(this ScomAlertDataView scomView, ScomConfiguration config)
        {
            try
            {
                var topHost = (scomView.TopLevelHostDisplayName.Match("Microsoft.SystemCenter"))
                ? scomView.MonitoringObjectDisplayName
                : scomView.TopLevelHostDisplayName;

                var mViewUrl = "";
                if (!config.ScomWebUrl.IsEmpty())
                    mViewUrl = config.ScomWebUrl + "?DisplayMode=Pivot&ViewType=AlertView&targetId=" +
                               scomView.MonitoringObjectId;
                return new FsDbAlert
                {
                    Guid = scomView.Id,
                    IsAvailable = scomView.EntityIsAvailable,
                    InMaintenance = scomView.MonitoringObjectInMaintenanceMode,
                    Group = scomView.GroupDisplayNames,
                    Host = topHost,
                    HostAlias =
                    (topHost.Match(@":\/\/"))
                        ? topHost
                        : topHost.RegReplace(@"\..*", ""),
                    HostPath = scomView.MonitoringObjectPath,
                    Value = scomView.Severity,
                    UpdateTime = DateTime.Now,


                    DisplayName = scomView.MonitoringObjectDisplayName,
                    HealthState = scomView.MonitoringObjectHealthState.ToHealthState(),
                    FullName = scomView.MonitoringObjectFullName,

                    SourceConnector = "ScomRepo." + config.ScomDb.GetConfigId(),
                    Url = mViewUrl,


                    AlertState = scomView.Severity.ToAlertState(),
                    Priority =  scomView.Priority,
                    Severity= scomView.Severity.ToAlertState(),
                    RepeatCount = scomView.RepeatCount,
                    ResolutionState = scomView.ResolutionState.ToResolutionState(),
                    
                    Owner = scomView.Owner,
                    ResolvedBy = scomView.ResolvedBy,

                    AlertStringName = scomView.AlertStringName,
                    AlertStringDescription = scomView.AlertStringDescription,

                    TimeRaised = scomView.TimeRaised,
                    TimeAdded = scomView.TimeAdded,
                    LastModified = scomView.LastModified,
                    TimeResolved = scomView.TimeResolved,
                    TimeResolutionStateLastModified = scomView.TimeResolutionStateLastModified,
                    ModificationTime = scomView.ModificationTime
                    
                };
            }
            catch (Exception exp)
            {
                Logger.Error("ToFsDbAlert: Error", exp);
                return new FsDbAlert(); 
            }
        }

        public static ResolutionState ToResolutionState(this byte scomValue)
        {
            try
            {
                ResolutionState resolution = (ResolutionState)Enum.ToObject(typeof(ResolutionState), scomValue);
                return resolution;
            }
            catch (Exception)
            {
                switch (scomValue)
                {
                    case 0:
                        return ResolutionState.New;
                    case 247:
                        return ResolutionState.Awaiting;
                    case 248:
                        return ResolutionState.Assigned;
                    case 249:
                        return ResolutionState.Acknowledged;
                    case 250:
                        return ResolutionState.Scheduled;
                    case 254:
                        return ResolutionState.Resolved;
                    case 255:
                        return ResolutionState.Closed;
                    default:
                        return ResolutionState.Unknown;
                }
            } 
            


           
        }

        public static AlertState ToAlertState(this int alertSeverity, string monitorname = "")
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
            switch (alertSeverity)
            {
                case 0: //Not Monitoring
                    return AlertState.Information;
                case 1:
                    return AlertState.Warning;
                case 2:
                    return AlertState.Critical;
                default:
                    return AlertState.Unknown;
            }
        }
    }
}
