namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("vData")]
    public partial class vData
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int DataID { get; set; }

        [Key]
        [Column(Order = 1)]
        public double Value { get; set; }

        public int? BiasedTime { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Time { get; set; }

        [Column(TypeName = "text")]
        public string Detail { get; set; }

        public DateTime? AgentTime { get; set; }

        public DateTime? AgentHour { get; set; }

        public DateTime? AgentDate { get; set; }

        public DateTime? AgentMonth { get; set; }

        [StringLength(4)]
        public string AgentYear { get; set; }
    }
}
