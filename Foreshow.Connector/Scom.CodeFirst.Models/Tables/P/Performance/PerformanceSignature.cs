namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PerformanceSignature")]
    public partial class PerformanceSignature
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public PerformanceSignature()
        {
            PerformanceSignatureHistories = new HashSet<PerformanceSignatureHistory>();
        }

        public Guid PerformanceSignatureId { get; set; }

        [Required]
        [StringLength(255)]
        public string ObjectName { get; set; }

        [Required]
        [StringLength(255)]
        public string CounterName { get; set; }

        [StringLength(255)]
        public string InstanceName { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid LearningRuleId { get; set; }

        public DateTime TimeAdded { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }

        public virtual Rule Rule { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PerformanceSignatureHistory> PerformanceSignatureHistories { get; set; }
    }
}
