namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("WarehouseModulePredecessor")]
    public partial class WarehouseModulePredecessor
    {
        [Key]
        [Column(Order = 0)]
        public Guid WarehouseModuleId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid PredecessorModuleId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 4)]
        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
