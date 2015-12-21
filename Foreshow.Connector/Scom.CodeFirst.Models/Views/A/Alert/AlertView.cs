namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AlertView")]
    public partial class AlertView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(255)]
        public string Name { get; set; }

        [StringLength(2000)]
        public string Description { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid MonitoringObjectId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid MonitoringClassId { get; set; }

        [Key]
        [Column(Order = 4)]
        public string MonitoringObjectDisplayName { get; set; }

        public string MonitoringObjectName { get; set; }

        public string MonitoringObjectPath { get; set; }

        [Key]
        [Column(Order = 5)]
        public string MonitoringObjectFullName { get; set; }

        [Key]
        [Column(Order = 6)]
        public bool IsMonitorAlert { get; set; }

        [Key]
        [Column(Order = 7)]
        public Guid ProblemId { get; set; }

        [Key]
        [Column(Order = 8)]
        public Guid MonitoringRuleId { get; set; }

        [Key]
        [Column(Order = 9)]
        public byte ResolutionState { get; set; }

        [Key]
        [Column(Order = 10)]
        public byte Priority { get; set; }

        [Key]
        [Column(Order = 11)]
        public byte Severity { get; set; }

        [Key]
        [Column(Order = 12)]
        [StringLength(256)]
        public string Category { get; set; }

        [StringLength(255)]
        public string Owner { get; set; }

        [StringLength(255)]
        public string ResolvedBy { get; set; }

        public DateTime? TimeRaised { get; set; }

        [Key]
        [Column(Order = 13)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 14)]
        public DateTime LastModified { get; set; }

        [StringLength(255)]
        public string LastModifiedBy { get; set; }

        public DateTime? TimeResolved { get; set; }

        [Key]
        [Column(Order = 15)]
        public DateTime TimeResolutionStateLastModified { get; set; }

        [StringLength(255)]
        public string CustomField1 { get; set; }

        [StringLength(255)]
        public string CustomField2 { get; set; }

        [StringLength(255)]
        public string CustomField3 { get; set; }

        [StringLength(255)]
        public string CustomField4 { get; set; }

        [StringLength(255)]
        public string CustomField5 { get; set; }

        [StringLength(255)]
        public string CustomField6 { get; set; }

        [StringLength(255)]
        public string CustomField7 { get; set; }

        [StringLength(255)]
        public string CustomField8 { get; set; }

        [StringLength(255)]
        public string CustomField9 { get; set; }

        [StringLength(255)]
        public string CustomField10 { get; set; }

        [StringLength(150)]
        public string TicketId { get; set; }

        public string Context { get; set; }

        public Guid? ConnectorId { get; set; }

        [Key]
        [Column(Order = 16)]
        public DateTime LastModifiedByNonConnector { get; set; }

        public bool? MonitoringObjectInMaintenanceMode { get; set; }

        public DateTime? MaintenanceModeLastModified { get; set; }

        public byte? MonitoringObjectHealthState { get; set; }

        public DateTime? StateLastModified { get; set; }

        [Key]
        [Column(Order = 17)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ConnectorStatus { get; set; }

        public Guid? TopLevelHostEntityId { get; set; }

        [Key]
        [Column(Order = 18)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RepeatCount { get; set; }

        public Guid? AlertStringId { get; set; }

        public string AlertStringName { get; set; }

        [StringLength(3)]
        public string LanguageCode { get; set; }

        public string AlertStringDescription { get; set; }

        public string AlertParams { get; set; }

        [StringLength(255)]
        public string SiteName { get; set; }
    }
}
