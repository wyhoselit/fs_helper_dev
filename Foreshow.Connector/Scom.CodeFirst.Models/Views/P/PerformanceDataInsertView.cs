namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PerformanceDataInsertView")]
    public partial class PerformanceDataInsertView
    {
        [Key]
        [Column(Order = 0)]
        public Guid PerformanceDataId { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PerformanceSourceInternalId { get; set; }

        public double? SampleValue { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime TimeSampled { get; set; }

        [Key]
        [Column(Order = 3)]
        public DateTime TimeAdded { get; set; }
    }
}
