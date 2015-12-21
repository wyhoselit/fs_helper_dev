namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$ModularChassis$DRACMCFreeSlotObj")]
    public partial class MT_Dell_ModularChassis_DRACMCFreeSlotObj
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [Required]
        [StringLength(256)]
        public string FreeSlots_DCEA4BC6_EE00_731B_2256_578DCE5B45BB { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Required]
        [StringLength(256)]
        public string OccupiedSlots_482C3F31_2E3B_7B07_5549_4E83A529DFEC { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
