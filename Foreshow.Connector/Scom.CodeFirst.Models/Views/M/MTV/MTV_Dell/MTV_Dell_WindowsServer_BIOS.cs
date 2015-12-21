namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$WindowsServer$BIOS")]
    public partial class MTV_Dell_WindowsServer_BIOS
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string CurrentLanguage_F56B441D_F44C_0E80_0CF8_4D133F63B167 { get; set; }

        [StringLength(256)]
        public string Manufacturer_6C46EEBD_22C0_53C0_CC26_0310CEA885E1 { get; set; }

        [StringLength(256)]
        public string Name_42FF229A_B3B8_23A0_3CD8_608EEA09A8CF { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string PrimaryBIOS_5281BBEA_2305_B2D6_C056_442C3CC471ED { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string SerialNumber_3A33CDED_1118_8915_A308_C33A6D88441F { get; set; }

        [StringLength(256)]
        public string SMBIOSBIOSVersion_8D3F0521_C813_0B9D_8728_63BDC71563B3 { get; set; }

        [StringLength(256)]
        public string SMBIOSMajorVersion_F63265E1_6E90_1D7A_6CDF_503D31E41945 { get; set; }

        [StringLength(256)]
        public string SMBIOSMinorVersion_1CF12DFA_D503_42FE_7870_8BB131916981 { get; set; }

        [StringLength(256)]
        public string SMBIOSPresent_4B9D6372_3BB0_60E6_E1DF_78DA2AD94BEA { get; set; }

        [StringLength(256)]
        public string Version_C3027591_6DC7_BCD5_37E7_BFCAC0C0BAF7 { get; set; }

        [StringLength(256)]
        public string DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
