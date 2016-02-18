namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("icon")]
    public partial class icon
    {
        public int iconid { get; set; }

        [Required]
        [StringLength(128)]
        public string name { get; set; }

        [StringLength(255)]
        public string description { get; set; }

        [Column(TypeName = "image")]
        public byte[] image { get; set; }

        public int? format { get; set; }

        public int? platform { get; set; }
    }
}
