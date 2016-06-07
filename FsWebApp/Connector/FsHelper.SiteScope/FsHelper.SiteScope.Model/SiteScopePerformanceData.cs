using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;

namespace FsHelper.SiteScope.Model
{
    public class SiteScopePerformanceData
    {
        public string GroupName { get; set; }
        public string MonitorName { get; set; }
        public string MonitorTargetName { get; set; }
        public string MonitorTargetIp { get; set; }
        public string MonitorType { get; set; }
        public string CounterName { get; set; }
        public string Value { get; set; }
        public ulong UnixTime { get; set; }

        public virtual DateTime UpdateTime
        {
            get
            {
                if (UnixTime.IsNull()) return new DateTime();
                return UnixTime.UnixTimestampToDateTime().ToLocalDateTime();
            }
        }
    }
}
