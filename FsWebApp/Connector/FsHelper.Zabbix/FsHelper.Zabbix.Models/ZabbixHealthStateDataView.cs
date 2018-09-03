using System;
using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FsHelper.Zabbix.Models
{
    public class ZabbixHealthStateDataView : ZabbixLastData
    {
        public ZabbixHealthState HealthState { get; set; }  = ZabbixHealthState.Unknown;
    }
}