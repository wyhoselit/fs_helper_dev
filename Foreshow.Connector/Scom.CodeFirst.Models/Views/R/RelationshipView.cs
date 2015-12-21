namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RelationshipView")]
    public partial class RelationshipView
    {
        [Key]
        [Column(Order = 0)]
        public Guid RelationshipId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid SourceEntityId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid TargetEntityId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid RelationshipTypeId { get; set; }

        [Key]
        [Column(Order = 4)]
        public bool IsDeleted { get; set; }

        [Key]
        [Column(Order = 5)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 6)]
        public DateTime LastModified { get; set; }

        [Key]
        [Column(Order = 7)]
        public Guid SourceTypeId { get; set; }

        [Key]
        [Column(Order = 8)]
        public Guid TargetTypeId { get; set; }
    }
}
