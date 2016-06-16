using System.Collections.Generic;
using System.Xml.Serialization;

namespace FsHelper.SiteScope.Model.Api
{
    [XmlType(AnonymousType = true)]
    public class PerformanceMonitorsGroup
    {
        /// <remarks />
        [XmlElement("monitor")]
        public List<PerformanceMonitorsGroupMonitor> Monitors { get; set; }

        /// <remarks />
        [XmlAttribute("name")]
        public string Name { get; set; }

        /// <remarks />
        [XmlAttribute("desc")]
        public string Desc { get; set; }
    }
}