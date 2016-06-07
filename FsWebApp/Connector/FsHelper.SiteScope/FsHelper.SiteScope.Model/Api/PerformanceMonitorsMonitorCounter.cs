using System.Xml.Serialization;

namespace FsHelper.SiteScope.Model.Api
{
    #region

    

    #endregion

    /// <remarks />
    [XmlType(AnonymousType = true)]
    public class PerformanceMonitorsMonitorCounter
    {
        /// <remarks />
        [XmlAttribute("name")]
        public string Name { get; set; }

        /// <remarks />
        [XmlAttribute("value")]
        public string Value { get; set; }

        /// <remarks />
        [XmlAttribute("quality")]
        public string Quality { get; set; }
    }
}