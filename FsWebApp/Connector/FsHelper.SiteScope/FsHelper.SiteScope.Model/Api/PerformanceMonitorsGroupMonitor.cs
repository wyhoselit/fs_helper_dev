using System.Collections.Generic;
using System.Xml.Serialization;

namespace FsHelper.SiteScope.Model.Api
{
    /// <remarks />
    [XmlType(AnonymousType = true)]
    public class PerformanceMonitorsGroupMonitor
    {
        /// <remarks />
        [XmlElement("counter")]
        public List<PerformanceMonitorsCounter> Counters { get; set; }

        /// <remarks />
        [XmlAttribute("type")]
        public string Type { get; set; }

        /// <remarks />
        [XmlAttribute("target")]
        public string Target { get; set; }

        /// <remarks />
        [XmlAttribute("targetIP")]
        public string TargetIp { get; set; }

        /// <remarks />
        [XmlAttribute("time")]
        public ulong Time { get; set; }

        /// <remarks />
        [XmlAttribute("quality")]
        public byte Quality { get; set; }

        /// <remarks />
        [XmlAttribute("name")]
        public string Name { get; set; }
    }
}