namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LanguagePackStaging")]
    public partial class LanguagePackStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid LanguagePackId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(3)]
        public string LanguageCode { get; set; }

        [Key]
        [Column(Order = 2)]
        public bool LanguageIsDefault { get; set; }

        public Guid? ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
