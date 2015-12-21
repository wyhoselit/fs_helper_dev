namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AlertCustomField")]
    public partial class AlertCustomField
    {
        [Key]
        public byte Ordinal { get; set; }

        [Required]
        [StringLength(255)]
        public string DisplayName { get; set; }
    }
}
