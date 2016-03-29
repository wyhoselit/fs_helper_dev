namespace FSHelper.Scom.Model
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Diagnostics.CodeAnalysis;

    #endregion

    [Table("PerformanceCounter")]
    public class ScomDbPerformanceCounter
    {
        [SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ScomDbPerformanceCounter()
        {
            //PerformanceSources = new HashSet<PerformanceSource>();
        }
        [Key]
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

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        //public virtual ICollection<PerformanceSource> PerformanceSources { get; set; }
    }
}