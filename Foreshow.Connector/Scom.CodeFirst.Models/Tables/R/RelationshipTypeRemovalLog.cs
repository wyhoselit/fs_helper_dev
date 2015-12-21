namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RelationshipTypeRemovalLog")]
    public partial class RelationshipTypeRemovalLog
    {
        [Key]
        [Column(Order = 0)]
        public Guid RelationshipTypeId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string RelationshipTypeName { get; set; }

        public Guid? BaseRelationshipTypeId { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime RelationshipTypeRemovalDate { get; set; }
    }
}
