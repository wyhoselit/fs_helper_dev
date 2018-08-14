namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("modtime")]
    public partial class modtime
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int tabid { get; set; }

        public int ins_upt { get; set; }

        public int del { get; set; }

        public int? id { get; set; }
    }
}
