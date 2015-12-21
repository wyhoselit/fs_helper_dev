namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EulaCurrent")]
    public partial class EulaCurrent
    {
        [Key]
        [StringLength(20)]
        public string LicenseType { get; set; }
    }
}
