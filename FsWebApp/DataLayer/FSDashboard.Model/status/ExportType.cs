using System.Xml.Serialization;

namespace FsDashboard.Model.status
{
    #region

    

    #endregion

    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public class ExportType
    {
        private ExportType[] subTypesField;

        /// <remarks />
        public string NodeId { get; set; }

        /// <remarks />
        public string BrowseName { get; set; }

        /// <remarks />
        public string Locale { get; set; }

        /// <remarks />
        [XmlArrayItem("ExportDataItem", IsNullable = false)]
        public ExportDataItem[] DataItems { get; set; }

        /// <remarks />
        [XmlArrayItem("ExportType", IsNullable = false)]
        public ExportType[] SubTypes { get; set; }

        /// <remarks />
        public object Components { get; set; }
    }
}