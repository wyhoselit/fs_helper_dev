namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DiscoveryClassStaging")]
    public partial class DiscoveryClassStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid DiscoveryClassId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid DiscoveryId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ManagedTypeId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
