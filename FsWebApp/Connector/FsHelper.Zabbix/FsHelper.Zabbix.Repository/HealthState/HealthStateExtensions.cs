using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FsHelper.Zabbix.Models;
using log4net;

namespace FsHelper.Zabbix.Repository.HealthState
{
    public static class HealthStateExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static ZabbixHealthStateDataViews ToZabbixHealthStateDataViews(this List<ZabbixLastData> lastData,
            List<ZabbixHostGroups> hostGroups)
        {
            return new ZabbixHealthStateDataViews(
                lastData.Select(l =>
                {
                    try
                    {
                        return new ZabbixHealthStateDataView
                        {
                            Groups = hostGroups.Where(w => w.HostId == l.HostId)
                                .Select(s => s.Groups)
                                .FirstOrDefault() ?? string.Empty,
                            Host = l.Host,
                            HostName = l.HostName,
                            ItemKey = l.ItemKey,
                            ItemName = l.ItemName,
                            Value = l.Value,
                            Clock = l.Clock,
                            HealthState =
                                (l.Value == 0) ? ZabbixHealthState.OffLine : ZabbixHealthState.OnLine
                        };
                    }
                    catch (Exception exp)
                    {
                        Logger.Warn($"ToZabbixHealthStateDataViews: Error", exp);
                        return new ZabbixHealthStateDataView
                        {
                            Groups = string.Empty,
                            Host = l.Host,
                            HostName = l.HostName,
                            ItemKey = l.ItemKey,
                            ItemName = l.ItemName,
                            Value = l.Value,
                            Clock = l.Clock,
                            HealthState =
                                (l.Value == 0) ? ZabbixHealthState.OffLine : ZabbixHealthState.OnLine
                        };
                    }
                })
                );
        }
    }
}