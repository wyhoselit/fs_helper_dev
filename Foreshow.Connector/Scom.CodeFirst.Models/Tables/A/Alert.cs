namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Alert")]
    public partial class Alert
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Alert()
        {
            AlertHistories = new HashSet<AlertHistory>();
        }

        public Guid AlertId { get; set; }

        [Required]
        [StringLength(255)]
        public string AlertName { get; set; }

        [StringLength(2000)]
        public string AlertDescription { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid ProblemId { get; set; }

        public bool IsMonitorAlert { get; set; }

        public Guid RuleId { get; set; }

        public byte ResolutionState { get; set; }

        public byte Priority { get; set; }

        public byte Severity { get; set; }

        [Required]
        [StringLength(256)]
        public string Category { get; set; }

        [StringLength(255)]
        public string Owner { get; set; }

        [StringLength(255)]
        public string ResolvedBy { get; set; }

        public DateTime? TimeRaised { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        [StringLength(255)]
        public string LastModifiedBy { get; set; }

        public DateTime LastModifiedExceptRepeatCount { get; set; }

        public DateTime? TimeResolved { get; set; }

        public DateTime TimeResolutionStateLastModified { get; set; }

        public DateTime TimeResolutionStateLastModifiedInDB { get; set; }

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

        public int RepeatCount { get; set; }

        public Guid? AlertStringId { get; set; }

        public string AlertParams { get; set; }

        [StringLength(255)]
        public string SiteName { get; set; }

        public Guid? ConnectorId { get; set; }

        public DateTime LastModifiedByNonConnector { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }

        public virtual Connector Connector { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AlertHistory> AlertHistories { get; set; }
    }
}
