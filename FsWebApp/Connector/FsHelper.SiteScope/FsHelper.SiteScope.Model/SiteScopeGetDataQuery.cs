using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.SiteScope.Model
{
    public class SiteScopeGetDataQuery
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string MonitorType { get; set; }
        public string MonitorType2 { get; set; }
        public string TargetServer { get; set; }
        public string TargetServer2 { get; set; }
        public string Granularity { get; set; }

        public SiteScopeGetDataQuery()
            :this(DateTime.UtcNow.AddMinutes(-2))
        {
            
        }

        public SiteScopeGetDataQuery(DateTime startTime)
        {
            StartTime = startTime;
            EndTime = DateTime.Now;
            MonitorType = string.Empty;
            MonitorType2 = string.Empty;
            TargetServer = string.Empty;
            TargetServer2 = string.Empty;
            Granularity = string.Empty;
        }


    }
}
