namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DiscoveryClassPropertyStaging")]
    public partial class DiscoveryClassPropertyStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid DiscoveryClassId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid DiscoveryId { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int DiscoveryPropertyOrder { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid ManagedTypePropertyId { get; set; }

        public int? InternalOrder { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
