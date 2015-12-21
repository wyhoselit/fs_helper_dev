namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Eula
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(20)]
        public string LicenseType { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(10)]
        public string Locale { get; set; }

        [Column("EULA")]
        [Required]
        public string EULA1 { get; set; }
    }
}
