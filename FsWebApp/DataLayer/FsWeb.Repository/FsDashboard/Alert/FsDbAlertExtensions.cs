using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using log4net;

namespace FsWeb.Repository.FsDashboard.Alert
{
    public static class FsDbAlertExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static List<FsAlertView> ToFsAlertViews(this FsDbAlertList alertList)
        {
            return alertList.Select(s => s.ToFsAlertView()).ToList();
        }

        public static FsAlertView ToFsAlertView(this FsDbAlert alertData)
        {
            if (alertData == null) return new FsAlertView();

            try
            {
                var config = FsDashboardRepository.FsDbConfig;
                var alertStateColor = config[AlertState.Unknown + "Color"];
                if (alertData.AlertState.HasValue)
                {
                    try
                    {
                        alertStateColor = config[alertData.AlertState.Value + "Color"];
                    }
                    catch (Exception)
                    {
                    }
                }
                var healthStateColor = config[AlertState.Unknown + "Color"];
                if (alertData.HealthState.HasValue)
                {
                    try
                    {
                        healthStateColor = config[alertData.HealthState.Value + "Color"];
                    }
                    catch (Exception)
                    {
                    }
                }
                return new FsAlertView
                {
                    Group = alertData.Group,
                    AlertState =
                        alertData.AlertState.HasValue ? (int) alertData.AlertState.Value : (int) AlertState.Unknown,
                    AlertStateDesc = alertData.AlertState?.ToString() ?? AlertState.Unknown.ToString(),
                    AlertStateColor = alertData.AlertState.HasValue ? alertStateColor : string.Empty,
                    HealthState =
                        alertData.HealthState.HasValue ? (int) alertData.HealthState.Value : (int) AlertState.Unknown,
                    HealthStateDesc = alertData.HealthState?.ToString() ?? string.Empty,
                    HealthStateColor = alertData.HealthState.HasValue
                        ? healthStateColor
                        : string.Empty,
                    Description = alertData.Description,
                    DisplayName = alertData.DisplayName,
                    Host = alertData.Host,
                    FullName = alertData.FullName,
                    HostAlias = alertData.HostAlias,
                    HostPath = alertData.HostPath,
                    IsAvailable = alertData.IsAvailable,
                    IsAvailableColor = alertData.IsAvailable.HasValue
                        ? (alertData.IsAvailable.Value
                            ? config[AlertState.OnLine + "Color"]
                            : config["notAvailableColor"]
                            )
                        : config[AlertState.Unknown + "Color"],
                    InMaintenance = alertData.InMaintenance,
                    InMaintenanceColor =
                        alertData.InMaintenance.HasValue
                            ? (alertData.InMaintenance.Value
                                ? config["MaintenanceColor"]
                                : config[AlertState.OnLine + "Color"]
                                )
                            : config[AlertState.Unknown + "Color"],
                    ModificationTime = alertData.ModificationTime,
                    UpdateTime = alertData.UpdateTime,
                    RawData = alertData.RawData,
                    MonitorName = alertData.RuleName,
                    IsHidden = false,
                    Url = alertData.Url,
                    Value = alertData.Value,
                    SourceConnector = alertData.SourceConnector,
                    AlertStringName = alertData.AlertStringName,
                    AlertStringDescription = alertData.AlertStringDescription,
                    ResolutionState = (int) alertData.ResolutionState,
                    ResolutionStateDesc = alertData.ResolutionState.ToString(),
                    Priority = alertData.Priority,
                    Severity = (int) alertData.Severity,
                    SeverityDesc = alertData.Severity.ToString(),
                    RepeatCount = alertData.RepeatCount,
                    Owner = alertData.Owner,
                    ResolvedBy = alertData.ResolvedBy,
                    TimeRaised = alertData.TimeRaised,
                    TimeAdded = alertData.TimeAdded,
                    LastModified = alertData.LastModified,
                    LastModifiedBy = alertData.LastModifiedBy,
                    TimeResolved = alertData.TimeResolved,
                    TimeResolutionStateLastModified = alertData.TimeResolutionStateLastModified
                };
            }
            catch (Exception exp)
            {
                Logger.Error($"ToFsAlertView Error: {alertData.ToJsonNullIgnore()}", exp);
            }
            return new FsAlertView();
        }
    }
}