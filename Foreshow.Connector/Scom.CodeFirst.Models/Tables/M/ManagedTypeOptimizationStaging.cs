namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ManagedTypeOptimizationStaging")]
    public partial class ManagedTypeOptimizationStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ManagedTypeOptimizationId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ManagedTypeOptimizationName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ManagedTypeId { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid ManagedTypePropertyId { get; set; }

        public int? InternalOrder { get; set; }

        public int? ColumnOrder { get; set; }
    }
}
