namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("WarehouseEntityWatermarkDependencyStaging")]
    public partial class WarehouseEntityWatermarkDependencyStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid WarehouseEntityId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid DependencyId { get; set; }
    }
}
