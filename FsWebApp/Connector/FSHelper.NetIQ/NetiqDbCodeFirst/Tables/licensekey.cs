namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("licensekey")]
    public partial class licensekey
    {
        [Key]
        public int lid { get; set; }

        [Required]
        [MaxLength(255)]
        public byte[] lickey { get; set; }

        public int submittime { get; set; }

        public int status { get; set; }
    }
}
