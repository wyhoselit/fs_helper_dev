namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FactRelationship")]
    public partial class FactRelationship
    {
        public Guid FactId { get; set; }

        public Guid FactRelationshipId { get; set; }

        public Guid RelationshipTypeId { get; set; }

        public Guid ManagementPackId { get; set; }

        public bool IsSourceToTarget { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual Fact Fact { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
