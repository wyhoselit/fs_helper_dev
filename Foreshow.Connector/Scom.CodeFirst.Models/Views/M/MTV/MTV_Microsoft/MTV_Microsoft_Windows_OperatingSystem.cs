namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$Windows$OperatingSystem")]
    public partial class MTV_Microsoft_Windows_OperatingSystem
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string OSVersion_53D6DEB6_BE2E_D1B6_D49E_A623518BD867 { get; set; }

        [StringLength(256)]
        public string SerialNumber_BBCA74A1_CAA9_9DFB_BE2B_0181615CBF00 { get; set; }

        public int? PhysicalMemory_708ED231_4FFB_71C2_ECE5_F07618E28419 { get; set; }

        [StringLength(256)]
        public string OSVersionDisplayName_36306EC9_FC98_F061_E7C8_C948ADAA53E2 { get; set; }

        public int? LogicalProcessors_5CAE4847_F75B_01D0_156E_1658D557B739 { get; set; }

        [StringLength(256)]
        public string SystemDrive_501BAB3F_69D3_1308_CD16_4AE327141610 { get; set; }

        [StringLength(256)]
        public string InstallDate_D848A085_8621_59DC_DBB2_AC3DAD80A8AC { get; set; }

        [StringLength(256)]
        public string MajorVersion_7F89B4E1_1051_35E5_C81E_52A20AA9BFEE { get; set; }

        [StringLength(256)]
        public string WindowsDirectory_D8E83F37_FBA2_B465_9A1C_B6FA364ADF0C { get; set; }

        [StringLength(256)]
        public string ServicePackVersion_A19047C1_1D3F_D9B0_21AE_8B4E5B444616 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Manufacturer_20CBB587_83E5_C349_0968_160DA79397DF { get; set; }

        [StringLength(256)]
        public string CSDVersion_AFE62B62_74FC_2F06_D8A0_DEE31F14CD33 { get; set; }

        [StringLength(256)]
        public string CountryCode_13102CDE_D8DC_A165_4BF1_AF6D2BAFAB4C { get; set; }

        [StringLength(256)]
        public string ProductType_05615BBD_C0ED_FD30_4FCC_987B12A11497 { get; set; }

        [StringLength(256)]
        public string BuildNumber_AD1AD242_439F_25C0_CF7B_39888EC1E8DA { get; set; }

        [StringLength(256)]
        public string OSLanguage_1C2E7A7A_5C63_0193_9006_A739FC09B592 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string MinorVersion_016338CC_E4CB_EBBD_4812_0A1770A4C4D3 { get; set; }

        [StringLength(256)]
        public string Locale_A816111C_ADD6_C6F8_B0C9_917E6EA19C42 { get; set; }

        [StringLength(256)]
        public string Description_DD9B5402_44CC_50D6_28F5_D2D82BD8738C { get; set; }

        [StringLength(256)]
        public string InstallType_EE64CB8B_1914_5627_2380_654E72500527 { get; set; }

        [StringLength(256)]
        public string PowerPlan_82E33F45_FA95_AE81_9A18_DFEC03F016EE { get; set; }

        [StringLength(256)]
        public string InstallType_F8BFE2D9_5D1D_AB8B_F370_BC77F8924599 { get; set; }

        [StringLength(256)]
        public string PowerPlan_68EE198F_ABF0_E151_D754_A2DAB9C44C23 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
