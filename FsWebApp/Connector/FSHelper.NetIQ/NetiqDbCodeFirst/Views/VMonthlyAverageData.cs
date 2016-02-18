namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("VMonthlyAverageData")]
    public partial class VMonthlyAverageData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int DataID { get; set; }

        public double? AvgValue { get; set; }

        public int? Time { get; set; }
    }
}
