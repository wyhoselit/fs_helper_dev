namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class vData2
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int DataID { get; set; }

        [Key]
        [Column(Order = 1)]
        public double Value { get; set; }

        public DateTime? AgentTime { get; set; }

        [StringLength(9)]
        public string DayOfWeek { get; set; }

        public int? Hour { get; set; }

        public int? Week { get; set; }

        public int? DayOfYear { get; set; }

        public int? Year { get; set; }
    }
}
