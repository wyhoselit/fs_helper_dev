namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ManagedTypeOptimization")]
    public partial class ManagedTypeOptimization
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

        public int? ColumnOrder { get; set; }

        [Key]
        [Column(Order = 5)]
        public DateTime TimeAdded { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
