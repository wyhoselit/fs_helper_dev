namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$RemoteAccess$RAC_Log")]
    public partial class MT_Dell_RemoteAccess_RAC_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_ProductType_ABFAA32A_4051_016F_C0AA_579069927ACF { get; set; }

        [StringLength(256)]
        public string Post_ProductType_ABFAA32A_4051_016F_C0AA_579069927ACF { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Description_323FAC15_E9BB_953A_6AFE_23C8C9EB2603 { get; set; }

        [StringLength(256)]
        public string Post_Description_323FAC15_E9BB_953A_6AFE_23C8C9EB2603 { get; set; }

        [StringLength(256)]
        public string Pre_Manufacturer_1B78085C_C2A3_E168_E6CB_114265EF7284 { get; set; }

        [StringLength(256)]
        public string Post_Manufacturer_1B78085C_C2A3_E168_E6CB_114265EF7284 { get; set; }

        [StringLength(256)]
        public string Pre_ServerHostName_503B610A_3638_E249_B070_2B455315860E { get; set; }

        [StringLength(256)]
        public string Post_ServerHostName_503B610A_3638_E249_B070_2B455315860E { get; set; }

        [StringLength(256)]
        public string Pre_Location_E24EB886_BD34_8355_EE75_A63E282D58E4 { get; set; }

        [StringLength(256)]
        public string Post_Location_E24EB886_BD34_8355_EE75_A63E282D58E4 { get; set; }

        [StringLength(256)]
        public string Pre_ProdName_73911C0F_8BBE_A337_AB18_56AEE508CF14 { get; set; }

        [StringLength(256)]
        public string Post_ProdName_73911C0F_8BBE_A337_AB18_56AEE508CF14 { get; set; }

        [StringLength(256)]
        public string Pre_ShortProductName_0261DE90_2E48_6D1D_EE92_BF786F16ECE2 { get; set; }

        [StringLength(256)]
        public string Post_ShortProductName_0261DE90_2E48_6D1D_EE92_BF786F16ECE2 { get; set; }

        [StringLength(256)]
        public string Pre_AssetTag_FD8A2268_6A51_EFD5_6FB5_3832165759FF { get; set; }

        [StringLength(256)]
        public string Post_AssetTag_FD8A2268_6A51_EFD5_6FB5_3832165759FF { get; set; }

        [StringLength(256)]
        public string Pre_IPAddress_57FE57EE_003A_143D_3D45_99E04F50B96A { get; set; }

        [StringLength(256)]
        public string Post_IPAddress_57FE57EE_003A_143D_3D45_99E04F50B96A { get; set; }

        [StringLength(256)]
        public string Pre_Version_C2E9213E_1B5C_44E9_DDB6_2BC1C79E2012 { get; set; }

        [StringLength(256)]
        public string Post_Version_C2E9213E_1B5C_44E9_DDB6_2BC1C79E2012 { get; set; }

        [StringLength(256)]
        public string Pre_FormFactor_49111F5B_3548_9429_0095_9B54D5D3FF75 { get; set; }

        [StringLength(256)]
        public string Post_FormFactor_49111F5B_3548_9429_0095_9B54D5D3FF75 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_UID_FB6E85AA_D8EF_7CC6_F3D8_2E03B29820B3 { get; set; }

        [StringLength(256)]
        public string Post_UID_FB6E85AA_D8EF_7CC6_F3D8_2E03B29820B3 { get; set; }

        [StringLength(256)]
        public string Pre_Firmware_9A39343E_11BF_CB61_0386_4E7C4C383AB3 { get; set; }

        [StringLength(256)]
        public string Post_Firmware_9A39343E_11BF_CB61_0386_4E7C4C383AB3 { get; set; }

        [StringLength(256)]
        public string Pre_DeviceKey_92C3D571_42C1_65C3_A529_796C49361F45 { get; set; }

        [StringLength(256)]
        public string Post_DeviceKey_92C3D571_42C1_65C3_A529_796C49361F45 { get; set; }

        [StringLength(256)]
        public string Pre_DataCenterName_860CCA2B_35D8_C5D9_94DB_19DD064B2C4F { get; set; }

        [StringLength(256)]
        public string Post_DataCenterName_860CCA2B_35D8_C5D9_94DB_19DD064B2C4F { get; set; }

        [StringLength(256)]
        public string Pre_OOBURL_446C762D_0BE6_4A13_5143_B2416C6D75C0 { get; set; }

        [StringLength(256)]
        public string Post_OOBURL_446C762D_0BE6_4A13_5143_B2416C6D75C0 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_ExpressServiceCode_895A8002_31CB_B9B4_CEA7_F9823D1B55AC { get; set; }

        [StringLength(256)]
        public string Post_ExpressServiceCode_895A8002_31CB_B9B4_CEA7_F9823D1B55AC { get; set; }

        [StringLength(256)]
        public string Pre_CommunityString_A9578228_161B_9DA0_54A5_D33904ACA11C { get; set; }

        [StringLength(256)]
        public string Post_CommunityString_A9578228_161B_9DA0_54A5_D33904ACA11C { get; set; }

        [StringLength(256)]
        public string Pre_ChassisTag_6B4FC694_7A05_E5B5_3015_2275AD57E26D { get; set; }

        [StringLength(256)]
        public string Post_ChassisTag_6B4FC694_7A05_E5B5_3015_2275AD57E26D { get; set; }

        [StringLength(256)]
        public string Pre_ServiceTag_93E13672_AAA1_FC5D_FA96_54F1535479B5 { get; set; }

        [StringLength(256)]
        public string Post_ServiceTag_93E13672_AAA1_FC5D_FA96_54F1535479B5 { get; set; }

        [StringLength(256)]
        public string Pre_ChassisName_41075F36_28D4_3675_DA5B_E8B8362BBFFB { get; set; }

        [StringLength(256)]
        public string Post_ChassisName_41075F36_28D4_3675_DA5B_E8B8362BBFFB { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
