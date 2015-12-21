namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MonitorStaging")]
    public partial class MonitorStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid MonitorId { get; set; }

        public Guid? MonitorTypeId { get; set; }

        public Guid? ParentMonitorId { get; set; }

        [Key]
        [Column(Order = 1)]
        public bool IsUnitMonitor { get; set; }

        [Key]
        [Column(Order = 2)]
        public bool IsAggregateMonitor { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool IsDependencyMonitor { get; set; }

        public Guid? ManagementPackId { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(256)]
        public string MonitorName { get; set; }

        [Key]
        [Column(Order = 5)]
        public byte MonitorAccessibility { get; set; }

        [Key]
        [Column(Order = 6)]
        public Guid TargetManagedEntityType { get; set; }

        public byte? MonitorEnabled { get; set; }

        [StringLength(256)]
        public string MonitorAlgorithm { get; set; }

        [StringLength(255)]
        public string AlgorithmParameter { get; set; }

        public Guid? RelationshipTypeId { get; set; }

        public Guid? MemberMonitorId { get; set; }

        public string ConfigurationXML { get; set; }

        [StringLength(256)]
        public string MonitorCategory { get; set; }

        public byte? MonitorPriority { get; set; }

        public bool? MonitorRemotable { get; set; }

        public byte? AlertOnState { get; set; }

        public bool? AlertAutoResolve { get; set; }

        public byte? AlertPriority { get; set; }

        public byte? AlertSeverity { get; set; }

        public Guid? RunAs { get; set; }

        public byte? MemberInMaintenance { get; set; }

        public byte? MemberUnavailable { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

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

        public bool? ConfirmDelivery { get; set; }
    }
}
