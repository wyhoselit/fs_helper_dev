namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DiscoveryRelationshipPropertyStaging")]
    public partial class DiscoveryRelationshipPropertyStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid DiscoveryRelationshipId { get; set; }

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
        public Guid RelationshipTypePropertyId { get; set; }

        public int? InternalOrder { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
