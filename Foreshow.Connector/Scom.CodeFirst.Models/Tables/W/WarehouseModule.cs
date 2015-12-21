namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("WarehouseModule")]
    public partial class WarehouseModule
    {
        public Guid WarehouseModuleId { get; set; }

        [Required]
        [StringLength(256)]
        public string WarehouseModuleName { get; set; }

        public Guid ManagementPackId { get; set; }

        public Guid ETLModuleId { get; set; }

        public byte WarehouseModuleType { get; set; }

        public Guid TargetWarehouseEntity { get; set; }

        public byte Accessibility { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
