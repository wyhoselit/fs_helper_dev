namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DiscoveryRelationship")]
    public partial class DiscoveryRelationship
    {
        public Guid DiscoveryRelationshipId { get; set; }

        public Guid DiscoveryId { get; set; }

        public Guid ManagementPackId { get; set; }

        public Guid RelationshipTypeId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }
    }
}
