namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Discovery")]
    public partial class Discovery
    {
        public Guid DiscoveryId { get; set; }

        [Required]
        [StringLength(256)]
        public string DiscoveryName { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte DiscoveryAccessibility { get; set; }

        public byte DiscoveryEnabled { get; set; }

        public Guid DiscoveryTarget { get; set; }

        public bool DiscoveryConfirmDelivery { get; set; }

        public bool DiscoveryRemotable { get; set; }

        public byte DiscoveryCategory { get; set; }

        public byte DiscoveryPriority { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }
    }
}
