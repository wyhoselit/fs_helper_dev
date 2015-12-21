namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PerformanceCounterSignatureHistoryView")]
    public partial class PerformanceCounterSignatureHistoryView
    {
        [Key]
        [Column(Order = 0)]
        public Guid PerformanceSignatureHistoryId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid PerformanceSignatureId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(255)]
        public string BusinessCycleUnit { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int BusinessCycleUnitMultiplier { get; set; }

        [Key]
        [Column(Order = 4)]
        public DateTime BusinessCycleStartTime { get; set; }

        [Key]
        [Column(Order = 5)]
        public double Sensitivity { get; set; }

        [Key]
        [Column(Order = 6)]
        public bool IsFrozen { get; set; }

        [Key]
        [Column(Order = 7)]
        public bool IsReset { get; set; }
    }
}
