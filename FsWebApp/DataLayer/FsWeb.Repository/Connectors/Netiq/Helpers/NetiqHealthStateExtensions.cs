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
            //var displayName = machineName
            //                + (!isMachineSame ? $";{view.MachineName}" : "")
            //                + ";" + view.ModLegend;
            //if (view.ModLegend.Match("pingmachine"))
            //{
            //    displayName = machineName;
            //}
            var hostPath = machineName
                            + (!isMachineSame ? $";{view.MachineName}" : "")
                            + (!isSernameSame ? $";{view.ServerName}" : "");
            var displayName = (isMachineSame ? view.ModLegend : view.ModLegend.Replace(machineName, $"@{view.MachineName}"));
            return new FsDbHealthState
            {
                IntId = view.DataID ?? 0,
                HostAlias = machineName,
                DisplayName = displayName,
                Description = $"{view.ModKSName}" + (isMachineSame ? "" : $";{view.MachineName}"),

                IsAvailable = view.JobStatusView.Match("running"),
                InMaintenance = view.InMaintenanceMode,
                TopGroup = view.Views,
                Group = view.Views,
                
                HealthState = view.HealthState?.ToHealthState() ?? AlertState.Unknown,
                AlertState = view.HealthState?.ToHealthState() ?? AlertState.Unknown,
                
                FullName = $"{hostPath};{view.KSLegend};",
                MonitorName = view.KSLegend,
                
                Host = machineName + (!isMachineSame ? $";{view.MachineName}" : ""),
                HostPath = hostPath,
                Value = view.LastVal ?? -1,
                ModificationTime = view.ModificationTime,
                UpdateTime = DateTime.Now,
                FsKey = machineName
                + (!isMachineSame ? $"${view.MachineName}" : "")
                + (!isSernameSame ? $"${view.ServerName}" : "")
                + $"${view.ModLegend}@{config.NetiqDb.GetConfigId()}",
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