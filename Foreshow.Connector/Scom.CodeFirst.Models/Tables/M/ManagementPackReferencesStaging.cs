namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ManagementPackReferencesStaging")]
    public partial class ManagementPackReferencesStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ManagementPackIdSource { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackIdReffedBy { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string AliasName { get; set; }
    }
}
