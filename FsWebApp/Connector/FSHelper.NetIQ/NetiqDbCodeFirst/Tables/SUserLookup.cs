namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SUserLookup")]
    public partial class SUserLookup
    {
        [Key]
        [MaxLength(85)]
        public byte[] SID { get; set; }

        [StringLength(255)]
        public string SName { get; set; }
    }
}
