using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsHelper.Zabbix.Models;
using log4net;

namespace FsWeb.Repository.Connectors.Zabbix.Helpers
{
    public static class ZabbixHealthStateExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static FsDbHealthStateList ToFsDbHealthStateList(this ZabbixHealthStateDataViews stateViews, ZabbixConfiguration config)
        {
            if (stateViews.IsNull()) return null;

            var stateList = new FsDbHealthStateList();
            if (stateViews.Any())
            {
                stateList.AddRange(stateViews.Select(
                    s => s.ToFsDbHealthState(config)
                    ));
            }
            return stateList;
        }
        public static FsDbHealthState ToFsDbHealthState(this ZabbixHealthStateDataView view, ZabbixConfiguration config)
        {
            return new FsDbHealthState
            {
                Group = view.Groups,
                TopGroup = view.Groups,
                DisplayName = view.HostName,
                HealthState = view.HealthState.ToHealState(),
                AlertState = view.HealthState.ToHealState(),
                FullName = $"{view.ItemName};{view.ItemKey};{view.Host};{view.HostName}",
                MonitorName = $"{view.ItemName}:{view.ItemKey}",
                Description = $"{view.ItemName}:{view.ItemKey}",
                Host = view.Host,
                HostAlias = view.Host,
                HostPath = $"{view.HostName}/{view.Host}",
                Value = view.Value,
                ModificationTime = view.UpdateTime,
                UpdateTime = DateTime.Now,
                SourceConnector = $"ZabbixRepo.{config.GetConfigId()}"
            };
        }

        public static AlertState ToHealState(this ZabbixHealthState state)
        {
            switch (state)
            {
                case ZabbixHealthState.OnLine:
                    return AlertState.OnLine;
                case ZabbixHealthState.OffLine:
                    return AlertState.Critical;
                default:
                    return AlertState.Unknown;
            }
        }
    }
}
