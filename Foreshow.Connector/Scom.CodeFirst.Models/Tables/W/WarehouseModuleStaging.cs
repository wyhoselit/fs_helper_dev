namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("WarehouseModuleStaging")]
    public partial class WarehouseModuleStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid WarehouseModuleId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string WarehouseModuleName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ETLModuleId { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte WarehouseModuleType { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid TargetWarehouseEntity { get; set; }

        [Key]
        [Column(Order = 6)]
        public byte Accessibility { get; set; }
    }
}
