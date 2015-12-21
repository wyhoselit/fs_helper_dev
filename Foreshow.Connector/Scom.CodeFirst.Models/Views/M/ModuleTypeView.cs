namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ModuleTypeView")]
    public partial class ModuleTypeView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Name { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte Accessibility { get; set; }

        public Guid? OutputMonitoringDataTypeId { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte Role { get; set; }

        [Key]
        [Column(Order = 5)]
        public bool CanGuaranteeDelivery { get; set; }

        [Key]
        [Column(Order = 6)]
        public bool IncludeSchemaTypes { get; set; }

        [Key]
        [Column(Order = 7)]
        public bool IsPassThrough { get; set; }

        [Key]
        [Column(Order = 8)]
        public bool IsStateful { get; set; }

        [Key]
        [Column(Order = 9)]
        public bool IsTriggerOnly { get; set; }

        [Key]
        [Column(Order = 10)]
        public bool Batching { get; set; }

        public string ImplementationXml { get; set; }

        public string ConfigurationXsd { get; set; }

        public string InputMonitoringDataTypes { get; set; }

        public Guid? RunAsId { get; set; }

        public bool? HasMonitoringPageSet { get; set; }

        [Key]
        [Column(Order = 11)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 12)]
        public DateTime LastModified { get; set; }

        [Key]
        [Column(Order = 13)]
        public bool ContentReadable { get; set; }

        public string DisplayName { get; set; }

        [StringLength(3)]
        public string LanguageCode { get; set; }

        public string Description { get; set; }
    }
}
