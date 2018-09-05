using System;
using Foreshow.Helper;

namespace FsHelper.Zabbix.Models
{
    public class ZabbixLastData
    {
        public string Groups { get; set; }
        public int HostId { get; set; }
        public string Host { get; set; }
        public string HostName { get; set; }
        public string ItemName { get; set; }
        public string ItemKey { get; set; }
        public double Value { get; set; }
        public int Clock { get; set; }
        public DateTime UpdateTime => Clock.UnixTimestampToDateTime();
    }
}