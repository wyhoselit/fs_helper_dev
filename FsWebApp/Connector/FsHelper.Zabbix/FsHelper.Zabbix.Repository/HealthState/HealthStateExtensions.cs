using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using FsHelper.Zabbix.Models;

namespace FsHelper.Zabbix.Repository.HealthState
{
    public static class HealthStateExtensions
    {
        public static ZabbixHealthStateDataViews ToZabbixHealthStateDataViews(this List<ZabbixLastData> lastData,List<ZabbixHostGroups> hostGroups)
        {
            return new ZabbixHealthStateDataViews(
                lastData.Select(l =>
                {
                    return new ZabbixHealthStateDataView
                    {
                        Groups = hostGroups.Where(w => w.HostId == l.HostId).DefaultIfEmpty().Select(s => s.Groups).FirstOrDefault()?? string.Empty,
                        Host = l.Host,
                        HostName = l.HostName,
                        ItemKey = l.ItemKey,
                        ItemName = l.ItemName,
                        Value = l.Value,
                        Clock = l.Clock,
                        HealthState =
                            (l.Value == 0) ? ZabbixHealthState.OffLine : ZabbixHealthState.OnLine
                    };
                })
                );
        }
    }
}