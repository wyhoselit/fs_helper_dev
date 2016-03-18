using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.SiteScope.Model
{
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class performanceMonitorsGroup
    {

        private performanceMonitorsGroupMonitor[] monitorField;

        private string nameField;

        private string descField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("monitor")]
        public performanceMonitorsGroupMonitor[] monitor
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
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string desc
        {
            get
            {
                return this.descField;
            }
            set
            {
                this.descField = value;
            }
        }
    }
}
