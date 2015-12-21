namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DomainTableIndexOptimizationHistory")]
    public partial class DomainTableIndexOptimizationHistory
    {
        [Key]
        public int DomainTableIndexOptimizationHistoryRowId { get; set; }

        public int DomainTableIndexRowId { get; set; }

        public DateTime OptimizationStartDateTime { get; set; }

        public int OptimizationDurationSeconds { get; set; }

        public double BeforeAvgFragmentationInPercent { get; set; }

        public double AfterAvgFragmentationInPercent { get; set; }

        [StringLength(50)]
        public string OptimizationMethod { get; set; }
    }
}
