using System.Xml.Serialization;

namespace FsHelper.SiteScope.Model.Api
{
    /// <remarks />
    [XmlType(AnonymousType = true)]
    //[XmlRoot(ElementName = "performanceMonitorsMonitor")]
    public class PerformanceMonitorsMonitor
    {
        /// <remarks />
        [XmlElement("counter")]
        public PerformanceMonitorsMonitorCounter[] Counter { get; set; }

        /// <remarks />
        [XmlAttribute("type")]
        public string Type { get; set; }
    }
}