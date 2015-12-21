namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MonitorOperationalState")]
    public partial class MonitorOperationalState
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MonitorOperationalState()
        {
            MonitorCausalityRules = new HashSet<MonitorCausalityRule>();
        }

        public Guid MonitorOperationalStateId { get; set; }

        [Required]
        [StringLength(256)]
        public string MonitorOperationalStateName { get; set; }

        public Guid MonitorId { get; set; }

        public Guid MonitorTypeStateId { get; set; }

        public byte HealthState { get; set; }

        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual Monitor Monitor { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MonitorCausalityRule> MonitorCausalityRules { get; set; }
    }
}
