namespace FSHelper.Scom.Model
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    [Table("PerformanceDataInsertView")]
    public class ScomDbPerformanceDataInsertView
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