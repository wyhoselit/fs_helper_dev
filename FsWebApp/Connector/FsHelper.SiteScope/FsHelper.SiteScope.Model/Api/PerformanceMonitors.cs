using System.Collections.Generic;
using System.Xml.Serialization;

namespace FsHelper.SiteScope.Model.Api
{
    /// <remarks />
    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", ElementName = "performanceMonitors", IsNullable = false)]
    public class PerformanceMonitors
    {
        /// <remarks />
        [XmlElement("monitor")]
        public List<PerformanceMonitorsGroupMonitor> Monitors { get; set; }

        /// <remarks />
        [XmlElement("group")]
        public List<PerformanceMonitorsGroup> Groups { get; set; }

        /// <remarks />
        [XmlAttribute("collector")]
        public string Collector { get; set; }

        /// <remarks />
        [XmlAttribute("collectorHost")]
        public string CollectorHost { get; set; }
    }
}