namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$Server$PSUnit_Log")]
    public partial class MT_Dell_Server_PSUnit_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Model_61FE2605_7728_7DCC_7CE5_763F0B0F0D6A { get; set; }

        [StringLength(256)]
        public string Post_Model_61FE2605_7728_7DCC_7CE5_763F0B0F0D6A { get; set; }

        [StringLength(256)]
        public string Pre_TotalOutputPower_5BDBBFB3_3C76_4172_8876_B139F6353A2F { get; set; }

        [StringLength(256)]
        public string Post_TotalOutputPower_5BDBBFB3_3C76_4172_8876_B139F6353A2F { get; set; }

        [StringLength(256)]
        public string Pre_DetailedState_BCECEFF6_1587_1112_5DBD_FC70383E5108 { get; set; }

        [StringLength(256)]
        public string Post_DetailedState_BCECEFF6_1587_1112_5DBD_FC70383E5108 { get; set; }

        [StringLength(256)]
        public string Pre_IsSwitchingSupply_650237C5_0531_FA9A_E583_023C184E9782 { get; set; }

        [StringLength(256)]
        public string Post_IsSwitchingSupply_650237C5_0531_FA9A_E583_023C184E9782 { get; set; }

        [StringLength(256)]
        public string Pre_ID_7DA6FAE3_188A_90DE_4D2A_8361F078263E { get; set; }

        [StringLength(256)]
        public string Post_ID_7DA6FAE3_188A_90DE_4D2A_8361F078263E { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_SerialNumber_4A87B010_06F9_A2DD_B16F_146254D4A8BE { get; set; }

        [StringLength(256)]
        public string Post_SerialNumber_4A87B010_06F9_A2DD_B16F_146254D4A8BE { get; set; }

        [StringLength(256)]
        public string Pre_Type_2991724D_1DDB_816B_2F4D_FA89335306D0 { get; set; }

        [StringLength(256)]
        public string Post_Type_2991724D_1DDB_816B_2F4D_FA89335306D0 { get; set; }

        [StringLength(256)]
        public string Pre_PartNumber_2D59D4B4_73FF_5991_3714_26E56156F0A2 { get; set; }

        [StringLength(256)]
        public string Post_PartNumber_2D59D4B4_73FF_5991_3714_26E56156F0A2 { get; set; }

        [StringLength(256)]
        public string Pre_Manufacturer_28DDF22F_470A_9B4B_DD75_33329971730E { get; set; }

        [StringLength(256)]
        public string Post_Manufacturer_28DDF22F_470A_9B4B_DD75_33329971730E { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
