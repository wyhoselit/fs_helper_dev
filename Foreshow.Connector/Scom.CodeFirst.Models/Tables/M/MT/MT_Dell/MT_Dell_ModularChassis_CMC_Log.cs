namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$ModularChassis$CMC_Log")]
    public partial class MT_Dell_ModularChassis_CMC_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_Manufacturer_6FA30BFD_DFF1_581C_37DD_5284C5D97B68 { get; set; }

        [StringLength(256)]
        public string Post_Manufacturer_6FA30BFD_DFF1_581C_37DD_5284C5D97B68 { get; set; }

        [StringLength(256)]
        public string Pre_Description_97E7D06F_53B9_784C_5487_6911026C8485 { get; set; }

        [StringLength(256)]
        public string Post_Description_97E7D06F_53B9_784C_5487_6911026C8485 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_ServiceTag_3C7AE503_6D92_9748_5F0D_883AAC841EA2 { get; set; }

        [StringLength(256)]
        public string Post_ServiceTag_3C7AE503_6D92_9748_5F0D_883AAC841EA2 { get; set; }

        [StringLength(256)]
        public string Pre_ShortProductName_3D0C1AA1_EA08_8E44_6614_A49D780542CA { get; set; }

        [StringLength(256)]
        public string Post_ShortProductName_3D0C1AA1_EA08_8E44_6614_A49D780542CA { get; set; }

        [StringLength(256)]
        public string Pre_UID_48F78423_4A84_F4BA_EA2C_CA0F909182FE { get; set; }

        [StringLength(256)]
        public string Post_UID_48F78423_4A84_F4BA_EA2C_CA0F909182FE { get; set; }

        [StringLength(256)]
        public string Pre_OOBURL_26F01E3E_95B0_9F16_87E1_16E83D6ED765 { get; set; }

        [StringLength(256)]
        public string Post_OOBURL_26F01E3E_95B0_9F16_87E1_16E83D6ED765 { get; set; }

        [StringLength(256)]
        public string Pre_Firmware_53EAE137_B8BC_C689_98E8_AAAA77E15AE0 { get; set; }

        [StringLength(256)]
        public string Post_Firmware_53EAE137_B8BC_C689_98E8_AAAA77E15AE0 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_AssetTag_5BE79DE6_79DD_693A_C2FF_59245CF3C9D6 { get; set; }

        [StringLength(256)]
        public string Post_AssetTag_5BE79DE6_79DD_693A_C2FF_59245CF3C9D6 { get; set; }

        [StringLength(256)]
        public string Pre_DeviceKey_21387C87_97A1_5556_9D3F_E3F31687DE53 { get; set; }

        [StringLength(256)]
        public string Post_DeviceKey_21387C87_97A1_5556_9D3F_E3F31687DE53 { get; set; }

        [StringLength(256)]
        public string Pre_Version_946D4D83_CABD_A868_1DB9_C89E72D0F639 { get; set; }

        [StringLength(256)]
        public string Post_Version_946D4D83_CABD_A868_1DB9_C89E72D0F639 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_CommunityString_815D16FF_EF55_3FA8_D1E8_D42F2E6FE79D { get; set; }

        [StringLength(256)]
        public string Post_CommunityString_815D16FF_EF55_3FA8_D1E8_D42F2E6FE79D { get; set; }

        [StringLength(256)]
        public string Pre_ProdName_59E399B4_0CFD_C5EE_C14D_176BA4FF9A7C { get; set; }

        [StringLength(256)]
        public string Post_ProdName_59E399B4_0CFD_C5EE_C14D_176BA4FF9A7C { get; set; }

        [StringLength(256)]
        public string Pre_ChassisName_A6A020F8_26FD_A071_211D_D469BF491C81 { get; set; }

        [StringLength(256)]
        public string Post_ChassisName_A6A020F8_26FD_A071_211D_D469BF491C81 { get; set; }

        [StringLength(256)]
        public string Pre_IPAddress_C232C486_C474_569A_9F14_C7F58F16A988 { get; set; }

        [StringLength(256)]
        public string Post_IPAddress_C232C486_C474_569A_9F14_C7F58F16A988 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
