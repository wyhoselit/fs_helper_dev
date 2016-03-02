namespace FsDashboard.Model.status
{
    #region

    using System.Xml.Serialization;

    #endregion

    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public class ExportType
    {
        private string nodeIdField;

        private string browseNameField;

        private string localeField;

        private ExportDataItem[] dataItemsField;

        private ExportType[] subTypesField;

        private object componentsField;

        private ExportType[] subTypes;

        /// <remarks />
        public string NodeId
        {
            get
            {
                return this.nodeIdField;
            }
            set
            {
                this.nodeIdField = value;
            }
        }

        /// <remarks />
        public string BrowseName
        {
            get
            {
                return this.browseNameField;
            }
            set
            {
                this.browseNameField = value;
            }
        }

        /// <remarks />
        public string Locale
        {
            get
            {
                return this.localeField;
            }
            set
            {
                this.localeField = value;
            }
        }

        /// <remarks />
        [XmlArrayItem("ExportDataItem", IsNullable = false)]
        public ExportDataItem[] DataItems
        {
            get
            {
                return this.dataItemsField;
            }
            set
            {
                this.dataItemsField = value;
            }
        }

        /// <remarks />
        [XmlArrayItem("ExportType", IsNullable = false)]
        public ExportType[] SubTypes
        {
            get
            {
                return this.subTypes;
            }
            set
            {
                this.subTypes = value;
            }
        }

        /// <remarks />
        public object Components
        {
            get
            {
                return this.componentsField;
            }
            set
            {
                this.componentsField = value;
            }
        }
    }
}