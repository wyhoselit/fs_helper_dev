namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DiscoveryRelationshipStaging")]
    public partial class DiscoveryRelationshipStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid DiscoveryRelationshipId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid DiscoveryId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid RelationshipTypeId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
