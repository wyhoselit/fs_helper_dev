namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("NonMPDisplayStringView")]
    public partial class NonMPDisplayStringView
    {
        [Key]
        [Column(Order = 0)]
        public Guid LTStringId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(3)]
        public string LanguageCode { get; set; }

        public string DisplayName { get; set; }

        public string Description { get; set; }
    }
}
