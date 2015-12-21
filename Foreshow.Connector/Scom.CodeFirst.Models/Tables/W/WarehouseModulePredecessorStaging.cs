namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("WarehouseModulePredecessorStaging")]
    public partial class WarehouseModulePredecessorStaging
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
    }
}
