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


        [XmlElement("group")]
        public List<PerformanceMonitorsGroup> Groups { get; set; }

        /// <remarks />
        [XmlAttribute("name")]
        public string Name { get; set; }


        [XmlAttribute("previousName")]
        public string PreviousName { get; set; }

        /// <remarks />
        [XmlAttribute("desc")]
        public string Desc { get; set; }
    }
}