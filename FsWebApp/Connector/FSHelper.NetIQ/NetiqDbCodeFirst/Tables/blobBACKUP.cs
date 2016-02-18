namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("blobBACKUP")]
    public partial class blobBACKUP
    {
        [Key]
        public int blobid { get; set; }

        [StringLength(255)]
        public string comment { get; set; }

        [Column(TypeName = "image")]
        public byte[] image { get; set; }
    }
}
