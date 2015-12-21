namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FactRelationshipDimStaging")]
    public partial class FactRelationshipDimStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid FactId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string FactName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid RelationshipTypeId { get; set; }

        public Guid? SourceDimensionId { get; set; }

        public Guid? TargetDimensionId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ManagementPackId { get; set; }
    }
}
