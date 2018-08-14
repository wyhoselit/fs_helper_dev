namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Version")]
    public partial class Version
    {
        [Key]
        [Column(Order = 0)]
        public string MachineName { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(20)]
        public string Component { get; set; }

        [Column("Version")]
        [Required]
        [StringLength(255)]
        public string Version1 { get; set; }
    }
}
