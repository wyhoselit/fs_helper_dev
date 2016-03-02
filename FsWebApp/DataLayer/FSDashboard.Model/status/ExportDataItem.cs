namespace FsDashboard.Model.status
{
    #region

    using System.Xml.Serialization;

    #endregion

    [XmlType(AnonymousType = true)]
    public class ExportDataItem
    {
        private string nodeIdField;

        private string browseNameField;

        private string descriptionField;

        private string dataTypeField;

        private bool isHistorizingField;

        private bool isVolatileField;

        private bool isReadOnlyField;

        private bool isOptionalModellingRuleField;

        private string valueField;

        private string dataItemTypeField;

        private float lowField;

        private float highField;

        private bool isGuaranteedDeliveryField;

        private object alarmsField;

        private object conditionsField;

        private sbyte valueRankField;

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
        public string Description
        {
            get
            {
                return this.descriptionField;
            }
            set
            {
                this.descriptionField = value;
            }
        }

        /// <remarks />
        public string DataType
        {
            get
            {
                return this.dataTypeField;
            }
            set
            {
                this.dataTypeField = value;
            }
        }

        /// <remarks />
        public bool IsHistorizing
        {
            get
            {
                return this.isHistorizingField;
            }
            set
            {
                this.isHistorizingField = value;
            }
        }

        /// <remarks />
        public bool IsVolatile
        {
            get
            {
                return this.isVolatileField;
            }
            set
            {
                this.isVolatileField = value;
            }
        }

        /// <remarks />
        public bool IsReadOnly
        {
            get
            {
                return this.isReadOnlyField;
            }
            set
            {
                this.isReadOnlyField = value;
            }
        }

        /// <remarks />
        public bool IsOptionalModellingRule
        {
            get
            {
                return this.isOptionalModellingRuleField;
            }
            set
            {
                this.isOptionalModellingRuleField = value;
            }
        }

        /// <remarks />
        public string Value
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
        public string DataItemType
        {
            get
            {
                return this.dataItemTypeField;
            }
            set
            {
                this.dataItemTypeField = value;
            }
        }

        /// <remarks />
        public float Low
        {
            get
            {
                return this.lowField;
            }
            set
            {
                this.lowField = value;
            }
        }

        /// <remarks />
        public float High
        {
            get
            {
                return this.highField;
            }
            set
            {
                this.highField = value;
            }
        }

        /// <remarks />
        public bool IsGuaranteedDelivery
        {
            get
            {
                return this.isGuaranteedDeliveryField;
            }
            set
            {
                this.isGuaranteedDeliveryField = value;
            }
        }

        /// <remarks />
        public object Alarms
        {
            get
            {
                return this.alarmsField;
            }
            set
            {
                this.alarmsField = value;
            }
        }

        /// <remarks />
        public object Conditions
        {
            get
            {
                return this.conditionsField;
            }
            set
            {
                this.conditionsField = value;
            }
        }

        /// <remarks />
        public sbyte ValueRank
        {
            get
            {
                return this.valueRankField;
            }
            set
            {
                this.valueRankField = value;
            }
        }
    }
}