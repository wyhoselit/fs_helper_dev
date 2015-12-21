namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$WindowsServer$ConnectorPhysicalDisk")]
    public partial class MTV_Dell_WindowsServer_ConnectorPhysicalDisk
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string AvailableRaidDiskSpace_5C9DABC8_7B5E_B391_BB37_2FDDE99974E7 { get; set; }

        [StringLength(256)]
        public string CapableSpeed_32006530_56FF_8016_3F7A_AD91BAE0E06B { get; set; }

        [StringLength(256)]
        public string Capacity_E34A3A5C_6CE8_66C6_4B2D_3AE4B25B75E7 { get; set; }

        [StringLength(256)]
        public string HotSpare_7AB661CF_A02A_45C2_9DE5_EF6002145D8A { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ID_CE291083_91A4_AE2C_F9CA_27471927466C { get; set; }

        [StringLength(256)]
        public string ManufactureDay_B5678332_DA89_23EB_D078_3A7A1B920972 { get; set; }

        [StringLength(256)]
        public string ManufactureWeek_434E04E6_4519_BBBA_7423_EE66F2DAD7E1 { get; set; }

        [StringLength(256)]
        public string ManufactureYear_C85AB6D0_D89D_EF2A_C229_8E650B225642 { get; set; }

        [StringLength(256)]
        public string MediaType_569548B3_7689_5661_A77E_BF2F0317AE90 { get; set; }

        [StringLength(256)]
        public string NegotiatedSpeed_75211350_18C4_F184_494D_200B444B61D6 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ProductID_0C14992A_C82B_7CA0_D8DA_CE783D05D3C6 { get; set; }

        [StringLength(256)]
        public string Revision_5D4F590F_DAD2_6D3A_1DC1_53A2B7561D39 { get; set; }

        [StringLength(256)]
        public string SASAddress_373F8B26_15E2_35E2_7CB4_9EFA218ABC77 { get; set; }

        [StringLength(256)]
        public string SerialNumber_D37E41B2_A820_E647_51B2_5536D2360684 { get; set; }

        [StringLength(256)]
        public string Type_4B8D6EFC_935F_70BF_977B_AC039BFB2529 { get; set; }

        [StringLength(256)]
        public string UsedRaidDiskSpace_709EEA10_ED4D_39F5_280D_C72181390357 { get; set; }

        [StringLength(256)]
        public string VendorID_ED6D1E05_F396_5530_3570_273BF8566E2C { get; set; }

        [StringLength(256)]
        public string Number_BD3489A1_B258_99C6_8980_02D0F5B2C5C5 { get; set; }

        [StringLength(256)]
        public string ID_29FCCA03_BAB5_386E_3CD5_473A4A06A423 { get; set; }

        [StringLength(256)]
        public string DeviceID_6BCB9D3C_B12F_50AA_FB2E_20606BE6A48F { get; set; }

        [StringLength(256)]
        public string DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
