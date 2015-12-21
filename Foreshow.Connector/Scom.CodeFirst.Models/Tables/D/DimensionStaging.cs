namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DimensionStaging")]
    public partial class DimensionStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid DimensionId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DimensionName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte Accessibility { get; set; }

        public Guid? Extends { get; set; }

        public bool? Reconcile { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte HierarchySupport { get; set; }

        [Key]
        [Column(Order = 5)]
        public bool InferredDimension { get; set; }

        [Key]
        [Column(Order = 6)]
        public Guid TargetId { get; set; }

        public Guid? Template { get; set; }
    }
}
