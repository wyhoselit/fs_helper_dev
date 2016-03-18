namespace FsHelper.SiteScope.Model
{
    #region

    using System.Xml.Serialization;

    #endregion

    /// <remarks />
    [XmlType(AnonymousType = true)]
    public class performanceMonitorsMonitorCounter
    {
        private string valueField;

        private string qualityField;

        private string nameField;

        /// <remarks />
        [XmlAttribute]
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

        /// <remarks />
        [XmlAttribute]
        public string value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }

        /// <remarks />
        [XmlAttribute]
        public string quality
        {
            get
            {
                return this.qualityField;
            }
            set
            {
                this.qualityField = value;
            }
        }
    }
}