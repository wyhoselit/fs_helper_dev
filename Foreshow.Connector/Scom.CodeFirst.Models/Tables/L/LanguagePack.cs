namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LanguagePack")]
    public partial class LanguagePack
    {
        public Guid LanguagePackId { get; set; }

        [Required]
        [StringLength(3)]
        public string LanguageCode { get; set; }

        public bool LanguageIsDefault { get; set; }

        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
