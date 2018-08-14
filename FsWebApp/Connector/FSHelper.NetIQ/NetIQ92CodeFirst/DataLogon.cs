namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DataLogon")]
    public partial class DataLogon
    {
        [Key]
        [Column(Order = 0)]
        public string MachineName { get; set; }

        public int? EndPoint { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int DataID { get; set; }

        public virtual DataHeader DataHeader { get; set; }
    }
}
