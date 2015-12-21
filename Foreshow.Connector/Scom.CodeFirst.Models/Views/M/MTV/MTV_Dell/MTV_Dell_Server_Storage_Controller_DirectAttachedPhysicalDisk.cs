namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$Server$Storage$Controller$DirectAttachedPhysicalDisk")]
    public partial class MTV_Dell_Server_Storage_Controller_DirectAttachedPhysicalDisk
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string AvailableRaidDiskSpace_E287AB56_F178_D9B8_15FB_6A098BB4BCD9 { get; set; }

        [StringLength(256)]
        public string CapableSpeed_D672DF32_0204_BB1C_3839_710B379041C2 { get; set; }

        [StringLength(256)]
        public string Capacity_647C3FB1_E261_F431_EE8C_D91B79C7A826 { get; set; }

        [StringLength(256)]
        public string DriveFormFactor_8AA05A9C_5047_61A0_0809_B0D0F94B2C46 { get; set; }

        [StringLength(256)]
        public string HotSpare_6362110E_ABF4_7251_0EE9_65DFF9301C6B { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ID_2AD52641_20C5_4D70_DE91_5916FEAF976A { get; set; }

        [StringLength(256)]
        public string ManufactureDay_69BAEFE3_EBBA_3189_CC37_B420CB13DF98 { get; set; }

        [StringLength(256)]
        public string ManufactureWeek_E40B847A_FCED_C3F4_1915_138AD9DE74B4 { get; set; }

        [StringLength(256)]
        public string ManufactureYear_F52FF89C_CECC_9EEC_786C_6343933D4C8B { get; set; }

        [StringLength(256)]
        public string MediaType_416AB92C_BA4A_234E_DC8D_7C51E28CFA4D { get; set; }

        [StringLength(256)]
        public string NegotiatedSpeed_9CF647FC_929F_B1F5_50E7_3D9E9E767570 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ProductID_B59C50C6_3C91_68A5_2F01_AF73382D5EAC { get; set; }

        [StringLength(256)]
        public string Revision_50347F67_D9DA_2FFC_3213_2B8CF2EAAD8A { get; set; }

        [StringLength(256)]
        public string SASAddress_2DDD242E_F90E_3A00_BDCA_B171F05BCF9B { get; set; }

        [StringLength(256)]
        public string SecurityState_329799FC_ADC6_B8DE_DD8A_F550B907AA9B { get; set; }

        [StringLength(256)]
        public string SerialNumber_74B4D903_62C9_F542_C912_080EEE25521A { get; set; }

        [StringLength(256)]
        public string Type_DBAD5F73_C280_EBFE_24FB_BF6AE7EEBC9C { get; set; }

        [StringLength(256)]
        public string UsedRaidDiskSpace_7958C6C4_3678_22F5_FED8_EDB717D310D9 { get; set; }

        [StringLength(256)]
        public string VendorID_FAF2DF6E_D01D_E9BC_AB44_1D3B81C9D7D9 { get; set; }

        [StringLength(256)]
        public string DeviceID_658DE30B_203C_2240_9788_408C99CC0367 { get; set; }

        [StringLength(256)]
        public string ID_6310613B_52DC_0450_1BFF_A97FAC0DAC9F { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
