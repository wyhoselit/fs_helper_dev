namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$ModularChassis$CMCFreeSlotObj_Log")]
    public partial class MT_Dell_ModularChassis_CMCFreeSlotObj_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_OccupiedSlots_BE970DB0_3181_3C90_D14E_8548EA593EC1 { get; set; }

        [StringLength(256)]
        public string Post_OccupiedSlots_BE970DB0_3181_3C90_D14E_8548EA593EC1 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_FreeSlots_9C30201C_4954_160C_6442_3A82ACC874AA { get; set; }

        [StringLength(256)]
        public string Post_FreeSlots_9C30201C_4954_160C_6442_3A82ACC874AA { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_ExtensionSlots_5EF4BB8F_F6F7_064D_F1D7_9DCD71A274C4 { get; set; }

        [StringLength(256)]
        public string Post_ExtensionSlots_5EF4BB8F_F6F7_064D_F1D7_9DCD71A274C4 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
