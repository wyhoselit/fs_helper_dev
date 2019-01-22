using System.Xml.Serialization;

namespace FsDashboard.Model.status
{
    #region

    

    #endregion

    [XmlType(AnonymousType = true)]
    public class ExportDataItem
    {
        /// <remarks />
        public string NodeId { get; set; }

        /// <remarks />
        public string BrowseName { get; set; }

        /// <remarks />
        public string Description { get; set; }

        /// <remarks />
        public string DataType { get; set; }

        /// <remarks />
        public bool IsHistorizing { get; set; }

        /// <remarks />
        public bool IsVolatile { get; set; }

        /// <remarks />
        public bool IsReadOnly { get; set; }

        /// <remarks />
        public bool IsOptionalModellingRule { get; set; }

        /// <remarks />
        public string Value { get; set; }

        /// <remarks />
        public string DataItemType { get; set; }

        /// <remarks />
        public float Low { get; set; }

        /// <remarks />
        public float High { get; set; }

        /// <remarks />
        public bool IsGuaranteedDelivery { get; set; }

        /// <remarks />
        public object Alarms { get; set; }

        /// <remarks />
        public object Conditions { get; set; }

        /// <remarks />
        public sbyte ValueRank { get; set; }
    }
}