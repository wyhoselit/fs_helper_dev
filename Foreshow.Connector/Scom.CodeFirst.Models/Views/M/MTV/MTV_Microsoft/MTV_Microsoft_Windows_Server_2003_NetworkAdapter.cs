namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$Windows$Server$2003$NetworkAdapter")]
    public partial class MTV_Microsoft_Windows_Server_2003_NetworkAdapter
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string Manufacturer_10081248_2313_0ACB_A0C8_8CAEB4C69BFD { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string IPAddress_5535AF5F_A554_DC23_7755_3A1CFA7D4959 { get; set; }

        [StringLength(256)]
        public string MACAddress_988754CD_A5FE_257B_8A4A_4867B4600EF5 { get; set; }

        [StringLength(256)]
        public string ServiceName_B814BB7A_2D1A_013A_9075_4F01AE5E048B { get; set; }

        [StringLength(256)]
        public string Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [StringLength(256)]
        public string Index_723428A1_B291_7AD2_97E3_D7CB47A47CF7 { get; set; }

        [StringLength(256)]
        public string DHCPEnabled_1820864D_1AC5_424D_19ED_5BEB422E36DA { get; set; }

        [StringLength(256)]
        public string DHCPHostname_00194596_D9F4_DD90_F982_7D3F65D82A18 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string PerfmonInstance_15CD0D38_0CDE_8F5D_AA77_53F487140907 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string DHCPServer_66DA53C7_257B_E48C_106A_58790C7649AF { get; set; }

        public int? Bandwidth_14315E08_D951_9B0E_439D_BC243C2EAF5F { get; set; }

        [StringLength(256)]
        public string DefaultIPGateway_506607B1_0460_773C_E776_7F236A0BCD5F { get; set; }

        public bool? IPEnabled_DDEAB80E_D4B4_2B04_89F5_49874C16DED1 { get; set; }

        [StringLength(256)]
        public string ProductName_F48D7E28_AE43_A94C_0763_B6D40B4F93F3 { get; set; }

        [StringLength(256)]
        public string IPSubnet_32E7BF39_6A49_10CF_7E1C_B888212A73F2 { get; set; }

        [StringLength(256)]
        public string AdapterType_7312FBB8_E9F0_65F1_4025_7252363B6695 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string DNSDomain_ED62BE42_1D7B_1099_E1F6_E302D527DDCF { get; set; }

        [StringLength(256)]
        public string Name_4C76A76A_1C63_4F95_77AD_13CCC16904C2 { get; set; }

        public int? MaxSpeed_C582236F_F803_08D5_48CE_E12B93B5DD66 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
