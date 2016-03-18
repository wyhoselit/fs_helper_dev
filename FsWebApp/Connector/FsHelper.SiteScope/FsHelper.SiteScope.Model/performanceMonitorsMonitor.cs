using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.SiteScope.Model
{

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class performanceMonitorsMonitor
    {

        private performanceMonitorsMonitorCounter[] counterField;

        private string typeField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("counter")]
        public performanceMonitorsMonitorCounter[] counter
        {
            get
            {
                return this.counterField;
            }
            set
            {
                this.counterField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }

}
