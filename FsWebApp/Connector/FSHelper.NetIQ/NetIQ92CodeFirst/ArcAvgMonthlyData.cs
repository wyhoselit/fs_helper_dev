namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ArcAvgMonthlyData")]
    public partial class ArcAvgMonthlyData
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int DataID { get; set; }

        [Key]
        [Column(Order = 1)]
        public double AvgValue { get; set; }

        [Key]
        [Column(Order = 2)]
        public double MinValue { get; set; }

        [Key]
        [Column(Order = 3)]
        public double MaxValue { get; set; }

        [Key]
        [Column(Order = 4)]
        public double SumValue { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CountValue { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Time { get; set; }

        [Key]
        [Column(Order = 7)]
        public DateTime SQLTime { get; set; }

        public int? BiasedTime { get; set; }

        [Key]
        [Column(Order = 8)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ModificationTime { get; set; }
    }
}
