using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.SiteScope.Model
{

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class performanceMonitors
    {

        private performanceMonitorsMonitor[] monitorField;
        private performanceMonitorsGroup[] groupField;

        private string collectorField;

        private string collectorHostField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("monitor")]
        public performanceMonitorsMonitor[] monitor
        {
            get
            {
                return this.monitorField;
            }
            set
            {
                this.monitorField = value;
            }
        }
        /// <remarks/>
        /// 
        [System.Xml.Serialization.XmlElementAttribute("group")]
        public performanceMonitorsGroup[] group
        {
            get
            {
                return this.groupField;
            }
            set
            {
                this.groupField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string collector
        {
            get
            {
                return this.collectorField;
            }
            set
            {
                this.collectorField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string collectorHost
        {
            get
            {
                return this.collectorHostField;
            }
            set
            {
                this.collectorHostField = value;
            }
        }
    }
}
