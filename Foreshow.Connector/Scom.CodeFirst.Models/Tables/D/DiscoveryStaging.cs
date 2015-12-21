namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DiscoveryStaging")]
    public partial class DiscoveryStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid DiscoveryId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DiscoveryName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte DiscoveryAccessibility { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte DiscoveryEnabled { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid DiscoveryTarget { get; set; }

        [Key]
        [Column(Order = 6)]
        public bool DiscoveryConfirmDelivery { get; set; }

        [Key]
        [Column(Order = 7)]
        public bool DiscoveryRemotable { get; set; }

        [Key]
        [Column(Order = 8)]
        public byte DiscoveryCategory { get; set; }

        [Key]
        [Column(Order = 9)]
        public byte DiscoveryPriority { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
