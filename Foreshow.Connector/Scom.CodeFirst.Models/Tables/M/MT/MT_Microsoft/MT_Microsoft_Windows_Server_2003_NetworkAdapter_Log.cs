namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Server$2003$NetworkAdapter_Log")]
    public partial class MT_Microsoft_Windows_Server_2003_NetworkAdapter_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_Manufacturer_10081248_2313_0ACB_A0C8_8CAEB4C69BFD { get; set; }

        [StringLength(256)]
        public string Post_Manufacturer_10081248_2313_0ACB_A0C8_8CAEB4C69BFD { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_IPAddress_5535AF5F_A554_DC23_7755_3A1CFA7D4959 { get; set; }

        [StringLength(256)]
        public string Post_IPAddress_5535AF5F_A554_DC23_7755_3A1CFA7D4959 { get; set; }

        [StringLength(256)]
        public string Pre_MACAddress_988754CD_A5FE_257B_8A4A_4867B4600EF5 { get; set; }

        [StringLength(256)]
        public string Post_MACAddress_988754CD_A5FE_257B_8A4A_4867B4600EF5 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceName_B814BB7A_2D1A_013A_9075_4F01AE5E048B { get; set; }

        [StringLength(256)]
        public string Post_ServiceName_B814BB7A_2D1A_013A_9075_4F01AE5E048B { get; set; }

        [StringLength(256)]
        public string Pre_Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [StringLength(256)]
        public string Post_Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [StringLength(256)]
        public string Pre_Index_723428A1_B291_7AD2_97E3_D7CB47A47CF7 { get; set; }

        [StringLength(256)]
        public string Post_Index_723428A1_B291_7AD2_97E3_D7CB47A47CF7 { get; set; }

        [StringLength(256)]
        public string Pre_DHCPEnabled_1820864D_1AC5_424D_19ED_5BEB422E36DA { get; set; }

        [StringLength(256)]
        public string Post_DHCPEnabled_1820864D_1AC5_424D_19ED_5BEB422E36DA { get; set; }

        [StringLength(256)]
        public string Pre_DHCPHostname_00194596_D9F4_DD90_F982_7D3F65D82A18 { get; set; }

        [StringLength(256)]
        public string Post_DHCPHostname_00194596_D9F4_DD90_F982_7D3F65D82A18 { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string Pre_PerfmonInstance_15CD0D38_0CDE_8F5D_AA77_53F487140907 { get; set; }

        [StringLength(256)]
        public string Post_PerfmonInstance_15CD0D38_0CDE_8F5D_AA77_53F487140907 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_DHCPServer_66DA53C7_257B_E48C_106A_58790C7649AF { get; set; }

        [StringLength(256)]
        public string Post_DHCPServer_66DA53C7_257B_E48C_106A_58790C7649AF { get; set; }

        public int? Pre_Bandwidth_14315E08_D951_9B0E_439D_BC243C2EAF5F { get; set; }

        public int? Post_Bandwidth_14315E08_D951_9B0E_439D_BC243C2EAF5F { get; set; }

        [StringLength(256)]
        public string Pre_DefaultIPGateway_506607B1_0460_773C_E776_7F236A0BCD5F { get; set; }

        [StringLength(256)]
        public string Post_DefaultIPGateway_506607B1_0460_773C_E776_7F236A0BCD5F { get; set; }

        public bool? Pre_IPEnabled_DDEAB80E_D4B4_2B04_89F5_49874C16DED1 { get; set; }

        public bool? Post_IPEnabled_DDEAB80E_D4B4_2B04_89F5_49874C16DED1 { get; set; }

        [StringLength(256)]
        public string Pre_ProductName_F48D7E28_AE43_A94C_0763_B6D40B4F93F3 { get; set; }

        [StringLength(256)]
        public string Post_ProductName_F48D7E28_AE43_A94C_0763_B6D40B4F93F3 { get; set; }

        [StringLength(256)]
        public string Pre_IPSubnet_32E7BF39_6A49_10CF_7E1C_B888212A73F2 { get; set; }

        [StringLength(256)]
        public string Post_IPSubnet_32E7BF39_6A49_10CF_7E1C_B888212A73F2 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_AdapterType_7312FBB8_E9F0_65F1_4025_7252363B6695 { get; set; }

        [StringLength(256)]
        public string Post_AdapterType_7312FBB8_E9F0_65F1_4025_7252363B6695 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_DNSDomain_ED62BE42_1D7B_1099_E1F6_E302D527DDCF { get; set; }

        [StringLength(256)]
        public string Post_DNSDomain_ED62BE42_1D7B_1099_E1F6_E302D527DDCF { get; set; }

        [StringLength(256)]
        public string Pre_Name_4C76A76A_1C63_4F95_77AD_13CCC16904C2 { get; set; }

        [StringLength(256)]
        public string Post_Name_4C76A76A_1C63_4F95_77AD_13CCC16904C2 { get; set; }

        public int? Pre_MaxSpeed_C582236F_F803_08D5_48CE_E12B93B5DD66 { get; set; }

        public int? Post_MaxSpeed_C582236F_F803_08D5_48CE_E12B93B5DD66 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
