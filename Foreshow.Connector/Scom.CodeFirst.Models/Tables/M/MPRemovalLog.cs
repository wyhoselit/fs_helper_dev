namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MPRemovalLog")]
    public partial class MPRemovalLog
    {
        [Key]
        [Column(Order = 0)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string MPName { get; set; }

        [StringLength(20)]
        public string MPVersion { get; set; }

        [StringLength(32)]
        public string MPKeyToken { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime MPRemovalDate { get; set; }
    }
}
