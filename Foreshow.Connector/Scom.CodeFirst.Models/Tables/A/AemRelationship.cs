namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AemRelationship")]
    public partial class AemRelationship
    {
        [Key]
        [Column(Order = 0)]
        public Guid SourceEntityId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid TargetEntityId { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte RelationshipTypeId { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public byte EntityTypeId { get; set; }
    }
}
