namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$Server$Storage$Controller$InternalPhysicalDisk_Log")]
    public partial class MT_Dell_Server_Storage_Controller_InternalPhysicalDisk_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_Revision_EF9EA8CA_D467_880F_F286_6F8C30152344 { get; set; }

        [StringLength(256)]
        public string Post_Revision_EF9EA8CA_D467_880F_F286_6F8C30152344 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_SerialNumber_AFB6472B_8848_A1A8_50E0_635DFF778E2B { get; set; }

        [StringLength(256)]
        public string Post_SerialNumber_AFB6472B_8848_A1A8_50E0_635DFF778E2B { get; set; }

        [StringLength(256)]
        public string Pre_ManufactureWeek_37BCCD2B_5C37_0634_63B0_72CBDEC7971A { get; set; }

        [StringLength(256)]
        public string Post_ManufactureWeek_37BCCD2B_5C37_0634_63B0_72CBDEC7971A { get; set; }

        [StringLength(256)]
        public string Pre_UsedRaidDiskSpace_28B8CBE6_9ADF_F5F4_5315_A646787791A5 { get; set; }

        [StringLength(256)]
        public string Post_UsedRaidDiskSpace_28B8CBE6_9ADF_F5F4_5315_A646787791A5 { get; set; }

        [StringLength(256)]
        public string Pre_HotSpare_79055B25_93C0_0C99_8FCB_B8F428BBE399 { get; set; }

        [StringLength(256)]
        public string Post_HotSpare_79055B25_93C0_0C99_8FCB_B8F428BBE399 { get; set; }

        [StringLength(256)]
        public string Pre_ProductID_83EAD47F_7CA0_8BE8_8FCC_3AE0B1DF393B { get; set; }

        [StringLength(256)]
        public string Post_ProductID_83EAD47F_7CA0_8BE8_8FCC_3AE0B1DF393B { get; set; }

        [StringLength(256)]
        public string Pre_ManufactureDay_E25782A9_872B_7641_AFBC_FC4CC6B0AD60 { get; set; }

        [StringLength(256)]
        public string Post_ManufactureDay_E25782A9_872B_7641_AFBC_FC4CC6B0AD60 { get; set; }

        [StringLength(256)]
        public string Pre_SASAddress_4EDFFA92_2F57_1CCD_ADD5_4027DEC71DAF { get; set; }

        [StringLength(256)]
        public string Post_SASAddress_4EDFFA92_2F57_1CCD_ADD5_4027DEC71DAF { get; set; }

        [StringLength(256)]
        public string Pre_ID_A09A8D65_4ADB_876F_1393_9E15EDFE79D0 { get; set; }

        [StringLength(256)]
        public string Post_ID_A09A8D65_4ADB_876F_1393_9E15EDFE79D0 { get; set; }

        [StringLength(256)]
        public string Pre_DriveFormFactor_ECDE8144_F57A_0B55_3B32_93728B524642 { get; set; }

        [StringLength(256)]
        public string Post_DriveFormFactor_ECDE8144_F57A_0B55_3B32_93728B524642 { get; set; }

        [StringLength(256)]
        public string Pre_ManufactureYear_1D3525EB_C14E_D815_B087_0E28D816A9D7 { get; set; }

        [StringLength(256)]
        public string Post_ManufactureYear_1D3525EB_C14E_D815_B087_0E28D816A9D7 { get; set; }

        [StringLength(256)]
        public string Pre_NegotiatedSpeed_9666BF79_4E04_44D7_B6CD_2A4329455C90 { get; set; }

        [StringLength(256)]
        public string Post_NegotiatedSpeed_9666BF79_4E04_44D7_B6CD_2A4329455C90 { get; set; }

        [StringLength(256)]
        public string Pre_Type_B051688F_BDF9_77AC_C2E1_9A67C228825C { get; set; }

        [StringLength(256)]
        public string Post_Type_B051688F_BDF9_77AC_C2E1_9A67C228825C { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Capacity_2CEA3D28_D9E5_C374_C18F_B95BA7506F58 { get; set; }

        [StringLength(256)]
        public string Post_Capacity_2CEA3D28_D9E5_C374_C18F_B95BA7506F58 { get; set; }

        [StringLength(256)]
        public string Pre_AvailableRaidDiskSpace_61C8F8CE_EA43_6168_D4E5_05D350FE8E64 { get; set; }

        [StringLength(256)]
        public string Post_AvailableRaidDiskSpace_61C8F8CE_EA43_6168_D4E5_05D350FE8E64 { get; set; }

        [StringLength(256)]
        public string Pre_SecurityState_1579B12D_1BE7_48B7_E9F5_CB2CAF323B68 { get; set; }

        [StringLength(256)]
        public string Post_SecurityState_1579B12D_1BE7_48B7_E9F5_CB2CAF323B68 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_MediaType_2A060292_B475_8934_97DC_121B2DF6F479 { get; set; }

        [StringLength(256)]
        public string Post_MediaType_2A060292_B475_8934_97DC_121B2DF6F479 { get; set; }

        [StringLength(256)]
        public string Pre_VendorID_67534D24_5C51_AFB9_931B_1038AB6EF6E0 { get; set; }

        [StringLength(256)]
        public string Post_VendorID_67534D24_5C51_AFB9_931B_1038AB6EF6E0 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_CapableSpeed_28AC8A24_B20E_5D67_8C75_3319C7515FC1 { get; set; }

        [StringLength(256)]
        public string Post_CapableSpeed_28AC8A24_B20E_5D67_8C75_3319C7515FC1 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
