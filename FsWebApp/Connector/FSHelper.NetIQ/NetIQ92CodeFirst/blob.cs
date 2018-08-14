namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("blob")]
    public partial class blob
    {
        public int blobid { get; set; }

        [StringLength(255)]
        public string comment { get; set; }

        [Column(TypeName = "image")]
        public byte[] image { get; set; }
    }
}
