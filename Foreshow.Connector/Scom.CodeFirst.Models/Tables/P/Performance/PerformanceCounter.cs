namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PerformanceCounter")]
    public partial class PerformanceCounter
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public PerformanceCounter()
        {
            PerformanceSources = new HashSet<PerformanceSource>();
        }

        public Guid PerformanceCounterId { get; set; }

        [Required]
        [StringLength(225)]
        public string ObjectName { get; set; }

        [Required]
        [StringLength(225)]
        public string CounterName { get; set; }

        public double ScaleFactor { get; set; }

        [Required]
        [StringLength(10)]
        public string ScaleLegend { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PerformanceSource> PerformanceSources { get; set; }
    }
}
