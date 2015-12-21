namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$Server$Storage$Controller$ExternalPhysicalDisk")]
    public partial class MTV_Dell_Server_Storage_Controller_ExternalPhysicalDisk
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string AvailableRaidDiskSpace_87597C32_4FB9_9CA5_7ECD_C2FC75F7DC72 { get; set; }

        [StringLength(256)]
        public string CapableSpeed_6A9E6848_EE85_262F_B9E8_F89D157CE56E { get; set; }

        [StringLength(256)]
        public string Capacity_F7C7B50F_518B_D90C_F577_646365C513AB { get; set; }

        [StringLength(256)]
        public string DriveFormFactor_1F9654DB_97F1_E540_F546_1C5C52695B3F { get; set; }

        [StringLength(256)]
        public string HotSpare_E1C1611D_6CD0_2914_CE72_9F52314E6639 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ID_A564F14D_6509_1568_6808_9EAF7A970820 { get; set; }

        [StringLength(256)]
        public string ManufactureDay_EBD209EC_8C6B_8CDF_755B_287729BA76AB { get; set; }

        [StringLength(256)]
        public string ManufactureWeek_438E0225_182C_5B92_AEEC_616DB5B0EC21 { get; set; }

        [StringLength(256)]
        public string ManufactureYear_90B26E30_0C50_DD0C_7AB2_BD3C76ACB1C5 { get; set; }

        [StringLength(256)]
        public string MediaType_2F597BC5_AF34_EA5B_A3B2_62537784D11E { get; set; }

        [StringLength(256)]
        public string NegotiatedSpeed_AA1C29DE_DA5A_FEF9_5231_29E830C27DB4 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ProductID_3F57923B_5648_93AD_ABFF_B0677BA4B706 { get; set; }

        [StringLength(256)]
        public string Revision_A3C25D74_FCA0_1CA5_1D2A_E16AFB957325 { get; set; }

        [StringLength(256)]
        public string SASAddress_D3A5B804_64A4_3547_6906_5D7C55B93185 { get; set; }

        [StringLength(256)]
        public string SecurityState_4A2E1AA3_FF0A_2C81_6872_5BD909F777C6 { get; set; }

        [StringLength(256)]
        public string SerialNumber_AAEB19FF_CA69_B694_8117_96BA29F06190 { get; set; }

        [StringLength(256)]
        public string Type_5658F76F_606D_1017_4076_EB6C4A02C7EB { get; set; }

        [StringLength(256)]
        public string UsedRaidDiskSpace_C74D2FDD_B8A6_EE2F_3DA6_9CB4CCC4FEFF { get; set; }

        [StringLength(256)]
        public string VendorID_80B79940_AFF6_44D0_0B9C_9061047845B6 { get; set; }

        [StringLength(256)]
        public string Number_71ACE375_CADC_C4F7_FA6A_F7B5A9B863C1 { get; set; }

        [StringLength(256)]
        public string ID_2921787B_6112_9292_A554_4943965E9635 { get; set; }

        [StringLength(256)]
        public string ID_FBA105D8_1DEB_01B3_BD50_57A5B9BB73AE { get; set; }

        [StringLength(256)]
        public string DeviceID_658DE30B_203C_2240_9788_408C99CC0367 { get; set; }

        [StringLength(256)]
        public string ID_6310613B_52DC_0450_1BFF_A97FAC0DAC9F { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
