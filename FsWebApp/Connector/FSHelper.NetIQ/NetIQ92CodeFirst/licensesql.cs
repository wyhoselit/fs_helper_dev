namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("licensesql")]
    public partial class licensesql
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(20)]
        public string viewname { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(1000)]
        public string sql { get; set; }
    }
}
