namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PerformanceCounterSignatureDataView")]
    public partial class PerformanceCounterSignatureDataView
    {
        [Key]
        [Column(Order = 0)]
        public Guid PerformanceSignatureHistoryId { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Order { get; set; }

        public double? Average { get; set; }

        public double? Deviation { get; set; }
    }
}
