namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Server$2003$PhysicalDisk_Log")]
    public partial class MT_Microsoft_Windows_Server_2003_PhysicalDisk_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_TotalHeads_5C49C246_172F_B6CC_A00F_4A49390860E5 { get; set; }

        [StringLength(256)]
        public string Post_TotalHeads_5C49C246_172F_B6CC_A00F_4A49390860E5 { get; set; }

        [StringLength(256)]
        public string Pre_SCSIPort_D7492C8C_1D7C_A1DF_4DFB_6ADB4599A1C7 { get; set; }

        [StringLength(256)]
        public string Post_SCSIPort_D7492C8C_1D7C_A1DF_4DFB_6ADB4599A1C7 { get; set; }

        [StringLength(256)]
        public string Pre_Caption_6DF6B128_B08C_822A_471C_FF8E274B47D3 { get; set; }

        [StringLength(256)]
        public string Post_Caption_6DF6B128_B08C_822A_471C_FF8E274B47D3 { get; set; }

        [StringLength(256)]
        public string Pre_TracksPerCylinder_CC39063C_3695_3A42_0558_1F702D4EF4A8 { get; set; }

        [StringLength(256)]
        public string Post_TracksPerCylinder_CC39063C_3695_3A42_0558_1F702D4EF4A8 { get; set; }

        [StringLength(256)]
        public string Pre_Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [StringLength(256)]
        public string Post_Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [StringLength(256)]
        public string Pre_Manufacturer_56FEBAE5_A089_8FA7_F9DB_A3492AB858AA { get; set; }

        [StringLength(256)]
        public string Post_Manufacturer_56FEBAE5_A089_8FA7_F9DB_A3492AB858AA { get; set; }

        [StringLength(256)]
        public string Pre_Index_E99F6B3C_850C_9255_E940_295FDF62A43D { get; set; }

        [StringLength(256)]
        public string Post_Index_E99F6B3C_850C_9255_E940_295FDF62A43D { get; set; }

        [StringLength(256)]
        public string Pre_TotalTracks_1A4BF21E_E7A8_909D_2CEB_F94B2ACC8DEB { get; set; }

        [StringLength(256)]
        public string Post_TotalTracks_1A4BF21E_E7A8_909D_2CEB_F94B2ACC8DEB { get; set; }

        [StringLength(256)]
        public string Pre_PerfmonInstance_0B0BF9C0_74FC_AE50_EDA3_BF0786ABD6B9 { get; set; }

        [StringLength(256)]
        public string Post_PerfmonInstance_0B0BF9C0_74FC_AE50_EDA3_BF0786ABD6B9 { get; set; }

        [StringLength(256)]
        public string Pre_TotalCylinders_2A01E3CC_53C1_9295_F974_4320FF088169 { get; set; }

        [StringLength(256)]
        public string Post_TotalCylinders_2A01E3CC_53C1_9295_F974_4320FF088169 { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string Pre_Size_72B375EF_4CB8_0791_663D_5897DAA1865C { get; set; }

        [StringLength(256)]
        public string Post_Size_72B375EF_4CB8_0791_663D_5897DAA1865C { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_TotalSectors_3922DA9F_4E41_E57B_526A_6C5D6316F939 { get; set; }

        [StringLength(256)]
        public string Post_TotalSectors_3922DA9F_4E41_E57B_526A_6C5D6316F939 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_Model_4EB57612_CC60_4F5F_5C71_69D59766564C { get; set; }

        [StringLength(256)]
        public string Post_Model_4EB57612_CC60_4F5F_5C71_69D59766564C { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_InterfaceType_41BF6891_93C3_A3E2_40D5_01ABDA14F9A4 { get; set; }

        [StringLength(256)]
        public string Post_InterfaceType_41BF6891_93C3_A3E2_40D5_01ABDA14F9A4 { get; set; }

        [StringLength(256)]
        public string Pre_Name_4C76A76A_1C63_4F95_77AD_13CCC16904C2 { get; set; }

        [StringLength(256)]
        public string Post_Name_4C76A76A_1C63_4F95_77AD_13CCC16904C2 { get; set; }

        [StringLength(256)]
        public string Pre_MediaType_65B4D410_6173_0B68_B995_67D419E95D10 { get; set; }

        [StringLength(256)]
        public string Post_MediaType_65B4D410_6173_0B68_B995_67D419E95D10 { get; set; }

        [StringLength(256)]
        public string Pre_PNPDeviceId_8274DD47_C76B_9378_6C9D_F73F1D09AA3E { get; set; }

        [StringLength(256)]
        public string Post_PNPDeviceId_8274DD47_C76B_9378_6C9D_F73F1D09AA3E { get; set; }

        [StringLength(256)]
        public string Pre_SCSITargetID_223F06C8_FCA2_404D_930B_714D016F089B { get; set; }

        [StringLength(256)]
        public string Post_SCSITargetID_223F06C8_FCA2_404D_930B_714D016F089B { get; set; }

        [StringLength(256)]
        public string Pre_SCSIBus_E2682E35_B01C_D9DC_7758_939EBE13F248 { get; set; }

        [StringLength(256)]
        public string Post_SCSIBus_E2682E35_B01C_D9DC_7758_939EBE13F248 { get; set; }

        [StringLength(256)]
        public string Pre_SCSILogicalUnit_CB56F1BE_733D_7743_3721_87A88ADA28E5 { get; set; }

        [StringLength(256)]
        public string Post_SCSILogicalUnit_CB56F1BE_733D_7743_3721_87A88ADA28E5 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
