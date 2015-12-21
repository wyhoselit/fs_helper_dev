namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PerformanceSignatureHistory")]
    public partial class PerformanceSignatureHistory
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public PerformanceSignatureHistory()
        {
            PerformanceSignatureDatas = new HashSet<PerformanceSignatureData>();
        }

        public Guid PerformanceSignatureHistoryId { get; set; }

        public Guid PerformanceSignatureId { get; set; }

        [Required]
        [StringLength(255)]
        public string BusinessCycleUnit { get; set; }

        public int BusinessCycleUnitMultiplier { get; set; }

        public DateTime BusinessCycleStartTime { get; set; }

        public double Sensitivity { get; set; }

        public bool IsFrozen { get; set; }

        public bool IsReset { get; set; }

        public DateTime LastModified { get; set; }

        public virtual PerformanceSignature PerformanceSignature { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PerformanceSignatureData> PerformanceSignatureDatas { get; set; }
    }
}
