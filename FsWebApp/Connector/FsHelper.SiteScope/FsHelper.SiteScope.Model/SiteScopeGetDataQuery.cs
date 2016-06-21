using System;

namespace FsHelper.SiteScope.Model
{
    public class SiteScopeGetDataQuery
    {
        public SiteScopeGetDataQuery()
            : this(16)
        {
        }

        public SiteScopeGetDataQuery(double startInMinute)
            :this( DateTime.UtcNow.AddMinutes(
                        startInMinute  < 0 ? startInMinute: - startInMinute 
                        )
                 )
        {
            
        }

        public SiteScopeGetDataQuery(DateTime startTime)
        {
            StartTime = startTime;
            EndTime = DateTime.Now.AddDays(1);
            MonitorType = string.Empty;
            MonitorType2 = string.Empty;
            TargetServer = string.Empty;
            TargetServer2 = string.Empty;
            Granularity = string.Empty;
        }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string MonitorType { get; set; }
        public string MonitorType2 { get; set; }
        public string TargetServer { get; set; }
        public string TargetServer2 { get; set; }
        public string Granularity { get; set; }
    }
}