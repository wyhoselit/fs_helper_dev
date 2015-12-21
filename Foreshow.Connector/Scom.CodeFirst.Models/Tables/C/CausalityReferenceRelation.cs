namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CausalityReferenceRelation")]
    public partial class CausalityReferenceRelation
    {
        [Key]
        [Column(Order = 0)]
        public Guid CausalityReferenceRelationId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid CausalityRuleId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid RelationshipTypeId { get; set; }

        [Key]
        [Column(Order = 4)]
        public bool RelationshipDirectionIsSourceToTarget { get; set; }

        public Guid? Scope { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Order { get; set; }

        [Key]
        [Column(Order = 6)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 7)]
        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        public virtual RelationshipType RelationshipType { get; set; }
    }
}
