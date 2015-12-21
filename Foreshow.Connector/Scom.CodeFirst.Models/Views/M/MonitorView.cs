namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MonitorView")]
    public partial class MonitorView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        public Guid? MonitorTypeId { get; set; }

        public Guid? ParentMonitorId { get; set; }

        [Key]
        [Column(Order = 1)]
        public bool IsUnitMonitor { get; set; }

        [Key]
        [Column(Order = 2)]
        public bool IsInternalRollupMonitor { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool IsExternalRollupMonitor { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(256)]
        public string Name { get; set; }

        [Key]
        [Column(Order = 6)]
        public byte Accessibility { get; set; }

        [Key]
        [Column(Order = 7)]
        public Guid TargetMonitoringClassId { get; set; }

        [Key]
        [Column(Order = 8)]
        public byte Enabled { get; set; }

        [StringLength(256)]
        public string Algorithm { get; set; }

        [StringLength(255)]
        public string AlgorithmParameter { get; set; }

        public Guid? MonitoringRelationshipClassId { get; set; }

        public Guid? MemberMonitorId { get; set; }

        public string ConfigurationXml { get; set; }

        [StringLength(256)]
        public string Category { get; set; }

        [Key]
        [Column(Order = 9)]
        public byte Priority { get; set; }

        [Key]
        [Column(Order = 10)]
        public bool Remotable { get; set; }

        public byte? AlertOnState { get; set; }

        public bool? AlertAutoResolve { get; set; }

        public byte? AlertPriority { get; set; }

        public byte? AlertSeverity { get; set; }

        public byte? MemberInMaintenance { get; set; }

        public byte? MemberUnavailable { get; set; }

        [Key]
        [Column(Order = 11)]
        public DateTime TimeAdded { get; set; }

        public Guid? AlertMessage { get; set; }

        [StringLength(255)]
        public string AlertParameter1 { get; set; }

        [StringLength(255)]
        public string AlertParameter2 { get; set; }

        [StringLength(255)]
        public string AlertParameter3 { get; set; }

        [StringLength(255)]
        public string AlertParameter4 { get; set; }

        [StringLength(255)]
        public string AlertParameter5 { get; set; }

        [StringLength(255)]
        public string AlertParameter6 { get; set; }

        [StringLength(255)]
        public string AlertParameter7 { get; set; }

        [StringLength(255)]
        public string AlertParameter8 { get; set; }

        [StringLength(255)]
        public string AlertParameter9 { get; set; }

        [StringLength(255)]
        public string AlertParameter10 { get; set; }

        [Key]
        [Column(Order = 12)]
        public DateTime LastModified { get; set; }

        public Guid? RunAsId { get; set; }

        [StringLength(256)]
        public string MemberMonitorName { get; set; }

        public string DisplayName { get; set; }

        [StringLength(3)]
        public string LanguageCode { get; set; }

        public string Description { get; set; }
    }
}
