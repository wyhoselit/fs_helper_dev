namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ManagementPackReference
    {
        [Key]
        [Column(Order = 0)]
        public Guid ManagementPackIdSource { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackIdReffedBy { get; set; }

        [Required]
        [StringLength(256)]
        public string AliasName { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        public virtual ManagementPack ManagementPack1 { get; set; }
    }
}
