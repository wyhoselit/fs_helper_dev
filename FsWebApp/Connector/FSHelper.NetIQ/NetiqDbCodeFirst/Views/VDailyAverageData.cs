namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("VDailyAverageData")]
    public partial class VDailyAverageData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int DataID { get; set; }

        public double? AvgValue { get; set; }

        public int? Time { get; set; }

        public int? MonthPart { get; set; }

        public int? YearPart { get; set; }
    }
}
