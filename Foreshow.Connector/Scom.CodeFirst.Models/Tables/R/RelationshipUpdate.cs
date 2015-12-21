namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RelationshipUpdate")]
    public partial class RelationshipUpdate
    {
        [Key]
        public Guid RelationshipId { get; set; }

        public Guid? RelationshipTypeId { get; set; }

        public Guid? SourceEntityId { get; set; }

        public Guid? TargetEntityId { get; set; }

        public bool? ShouldUpdate { get; set; }
    }
}
