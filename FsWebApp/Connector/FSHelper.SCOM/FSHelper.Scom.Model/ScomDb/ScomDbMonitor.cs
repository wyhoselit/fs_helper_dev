namespace FSHelper.Scom.Model
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    [Table("Monitor")]
    public class ScomDbMonitor
    {
        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        //public ScomDbMonitor()
        //{
        //InstanceOverrides = new HashSet<InstanceOverride>();
        //Monitor1 = new HashSet<Monitor>();
        //Monitor11 = new HashSet<Monitor>();
        //MonitorCausalityRules = new HashSet<MonitorCausalityRule>();
        //MonitorOperationalStates = new HashSet<MonitorOperationalState>();
        //States = new HashSet<State>();
        //}
        [Key]
        public Guid MonitorId { get; set; }

        //public Guid? MonitorTypeId { get; set; }

        //public Guid? ParentMonitorId { get; set; }

        //public bool IsUnitMonitor { get; set; }

        //public bool IsAggregateMonitor { get; set; }

        //public bool IsDependencyMonitor { get; set; }

        public Guid ManagementPackId { get; set; }

        [Required]
        [StringLength(256)]
        public string MonitorName { get; set; }

        //public byte MonitorAccessibility { get; set; }

        public Guid TargetManagedEntityType { get; set; }

        public byte MonitorEnabled { get; set; }

        //[StringLength(256)]
        //public string MonitorAlgorithm { get; set; }

        //[StringLength(255)]
        //public string AlgorithmParameter { get; set; }

        //public Guid? RelationshipTypeId { get; set; }

        //public Guid? MemberMonitorId { get; set; }

        //public string ConfigurationXML { get; set; }

        //[StringLength(256)]
        //public string MonitorCategory { get; set; }

        //public byte MonitorPriority { get; set; }

        //public bool MonitorRemotable { get; set; }

        //public byte? AlertOnState { get; set; }

        //public bool? AlertAutoResolve { get; set; }

        //public byte? AlertPriority { get; set; }

        //public byte? AlertSeverity { get; set; }

        //public Guid? RunAs { get; set; }

        //public byte? MemberInMaintenance { get; set; }

        //public byte? MemberUnavailable { get; set; }

        //[StringLength(255)]
        //public string Comment { get; set; }

        //public DateTime TimeAdded { get; set; }

        //public DateTime LastModified { get; set; }

        //public Guid? AlertMessage { get; set; }

        //[StringLength(255)]
        //public string AlertParameter1 { get; set; }

        //[StringLength(255)]
        //public string AlertParameter2 { get; set; }

        //[StringLength(255)]
        //public string AlertParameter3 { get; set; }

        //[StringLength(255)]
        //public string AlertParameter4 { get; set; }

        //[StringLength(255)]
        //public string AlertParameter5 { get; set; }

        //[StringLength(255)]
        //public string AlertParameter6 { get; set; }

        //[StringLength(255)]
        //public string AlertParameter7 { get; set; }

        //[StringLength(255)]
        //public string AlertParameter8 { get; set; }

        //[StringLength(255)]
        //public string AlertParameter9 { get; set; }

        //[StringLength(255)]
        //public string AlertParameter10 { get; set; }

        //public bool? ConfirmDelivery { get; set; }

        //public virtual ManagedType ManagedType { get; set; }

        //public virtual ManagementPack ManagementPack { get; set; }

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        //public virtual ICollection<InstanceOverride> InstanceOverrides { get; set; }

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        //public virtual ICollection<Monitor> Monitor1 { get; set; }

        //public virtual Monitor Monitor2 { get; set; }

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        //public virtual ICollection<Monitor> Monitor11 { get; set; }

        //public virtual Monitor Monitor3 { get; set; }

        //public virtual MonitorType MonitorType { get; set; }

        //public virtual SecureReference SecureReference { get; set; }

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        //public virtual ICollection<MonitorCausalityRule> MonitorCausalityRules { get; set; }

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        //public virtual ICollection<MonitorOperationalState> MonitorOperationalStates { get; set; }

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        //public virtual ICollection<State> States { get; set; }
    }
}