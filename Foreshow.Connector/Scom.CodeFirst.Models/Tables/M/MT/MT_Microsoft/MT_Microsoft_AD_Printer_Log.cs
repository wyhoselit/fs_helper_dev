namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$AD$Printer_Log")]
    public partial class MT_Microsoft_AD_Printer_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_PrintColor_53A72929_18CA_49EA_4D3C_3096A8DF0D21 { get; set; }

        [StringLength(256)]
        public string Post_PrintColor_53A72929_18CA_49EA_4D3C_3096A8DF0D21 { get; set; }

        [StringLength(2000)]
        public string Pre_PrintNetworkAddress_BD7BE840_C4C6_F688_4ADA_95AE7E8AA7FE { get; set; }

        [StringLength(2000)]
        public string Post_PrintNetworkAddress_BD7BE840_C4C6_F688_4ADA_95AE7E8AA7FE { get; set; }

        [StringLength(2000)]
        public string Pre_Url_C0F9D272_0A47_461E_AD13_B95E02517CED { get; set; }

        [StringLength(2000)]
        public string Post_Url_C0F9D272_0A47_461E_AD13_B95E02517CED { get; set; }

        public DateTime? Pre_ModifyTimeStamp_5DB6AF3D_D6D8_9053_794E_13D5B98BE686 { get; set; }

        public DateTime? Post_ModifyTimeStamp_5DB6AF3D_D6D8_9053_794E_13D5B98BE686 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(1024)]
        public string Pre_UNCName_62343E5A_B82B_487D_6AE6_37F9C355A1E7 { get; set; }

        [StringLength(1024)]
        public string Post_UNCName_62343E5A_B82B_487D_6AE6_37F9C355A1E7 { get; set; }

        [StringLength(256)]
        public string Pre_PrintMemory_FE07C5BA_659E_2B01_D89B_A691B6A7A17E { get; set; }

        [StringLength(256)]
        public string Post_PrintMemory_FE07C5BA_659E_2B01_D89B_A691B6A7A17E { get; set; }

        public DateTime? Pre_WhenChanged_22CADE7F_622A_AB34_D7B1_39A7F05A5180 { get; set; }

        public DateTime? Post_WhenChanged_22CADE7F_622A_AB34_D7B1_39A7F05A5180 { get; set; }

        [StringLength(2000)]
        public string Pre_PrintMACAddress_4FDA9F00_4A2C_2E4A_1563_084E291E5EF4 { get; set; }

        [StringLength(2000)]
        public string Post_PrintMACAddress_4FDA9F00_4A2C_2E4A_1563_084E291E5EF4 { get; set; }

        [StringLength(256)]
        public string Pre_VersionNumber_30B2A018_F3D1_9450_9C1C_62EEDEE82221 { get; set; }

        [StringLength(256)]
        public string Post_VersionNumber_30B2A018_F3D1_9450_9C1C_62EEDEE82221 { get; set; }

        [StringLength(2000)]
        public string Pre_PrintShareName_B2C290D3_4E73_7497_A582_2507B76FB49D { get; set; }

        [StringLength(2000)]
        public string Post_PrintShareName_B2C290D3_4E73_7497_A582_2507B76FB49D { get; set; }

        public bool? Pre_IsDeleted_1E09AFA9_591C_287A_904B_9AEDF9A50E63 { get; set; }

        public bool? Post_IsDeleted_1E09AFA9_591C_287A_904B_9AEDF9A50E63 { get; set; }

        public int? Pre_PrintMaxResolutionSupported_E52985F1_7D0D_F703_8F9C_E8299FB64BE3 { get; set; }

        public int? Post_PrintMaxResolutionSupported_E52985F1_7D0D_F703_8F9C_E8299FB64BE3 { get; set; }

        [StringLength(256)]
        public string Pre_PrintCollate_DE368101_1779_3461_6208_68A806BDB8E3 { get; set; }

        [StringLength(256)]
        public string Post_PrintCollate_DE368101_1779_3461_6208_68A806BDB8E3 { get; set; }

        [StringLength(256)]
        public string Pre_PrintStaplingSupported_F30B828E_4DEA_85B9_FE04_A15D7C322BB8 { get; set; }

        [StringLength(256)]
        public string Post_PrintStaplingSupported_F30B828E_4DEA_85B9_FE04_A15D7C322BB8 { get; set; }

        [StringLength(256)]
        public string Pre_CanonicalName_50B74E14_8C2E_8989_A487_3475408E385D { get; set; }

        [StringLength(256)]
        public string Post_CanonicalName_50B74E14_8C2E_8989_A487_3475408E385D { get; set; }

        [StringLength(2000)]
        public string Pre_AssetNumber_1F54C0D2_FEAE_F99D_3387_94503DACA1E8 { get; set; }

        [StringLength(2000)]
        public string Post_AssetNumber_1F54C0D2_FEAE_F99D_3387_94503DACA1E8 { get; set; }

        [StringLength(256)]
        public string Pre_Fullname_A00A1CF4_E9AA_AA23_22D9_335B7F4330D5 { get; set; }

        [StringLength(256)]
        public string Post_Fullname_A00A1CF4_E9AA_AA23_22D9_335B7F4330D5 { get; set; }

        [StringLength(2000)]
        public string Pre_PrintRateUnit_1B83E0CE_5C85_28B6_1F58_680A82979097 { get; set; }

        [StringLength(2000)]
        public string Post_PrintRateUnit_1B83E0CE_5C85_28B6_1F58_680A82979097 { get; set; }

        [StringLength(2000)]
        public string Pre_PrintNotify_6070B651_B8FB_D399_1EFA_233E8034F2E9 { get; set; }

        [StringLength(2000)]
        public string Post_PrintNotify_6070B651_B8FB_D399_1EFA_233E8034F2E9 { get; set; }

        [StringLength(2000)]
        public string Pre_PrintMediaReady_8E44D139_05AB_4E1F_4727_3831FEE0B069 { get; set; }

        [StringLength(2000)]
        public string Post_PrintMediaReady_8E44D139_05AB_4E1F_4727_3831FEE0B069 { get; set; }

        [StringLength(2000)]
        public string Pre_Description_2F16A0E1_415A_DB2A_C85E_C0BAB6C85BFD { get; set; }

        [StringLength(2000)]
        public string Post_Description_2F16A0E1_415A_DB2A_C85E_C0BAB6C85BFD { get; set; }

        [StringLength(256)]
        public string Pre_ManagedBy_FF353475_8567_AA90_6D2E_80E7E2474901 { get; set; }

        [StringLength(256)]
        public string Post_ManagedBy_FF353475_8567_AA90_6D2E_80E7E2474901 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_ShortServerName_E6AC4EB6_9225_1559_17C8_73A01641632E { get; set; }

        [StringLength(256)]
        public string Post_ShortServerName_E6AC4EB6_9225_1559_17C8_73A01641632E { get; set; }

        [StringLength(2000)]
        public string Pre_PortName_21F5E6DA_27C8_1C47_788F_263F792CBB4D { get; set; }

        [StringLength(2000)]
        public string Post_PortName_21F5E6DA_27C8_1C47_788F_263F792CBB4D { get; set; }

        [StringLength(256)]
        public string Pre_WWWHomePage_81548897_7E21_0E66_2A78_F3E9FF0AC45B { get; set; }

        [StringLength(256)]
        public string Post_WWWHomePage_81548897_7E21_0E66_2A78_F3E9FF0AC45B { get; set; }

        [StringLength(2000)]
        public string Pre_PrintOwner_B455CEF8_4E38_8477_5E04_928BE5EA0C7C { get; set; }

        [StringLength(2000)]
        public string Post_PrintOwner_B455CEF8_4E38_8477_5E04_928BE5EA0C7C { get; set; }

        [StringLength(256)]
        public string Pre_Keywords_8AAC7E7F_007F_FFF2_3288_E4A2A7276594 { get; set; }

        [StringLength(256)]
        public string Post_Keywords_8AAC7E7F_007F_FFF2_3288_E4A2A7276594 { get; set; }

        [StringLength(256)]
        public string Pre_DriverVersion_7295F127_DC62_09C1_C6EC_A4815F4018FC { get; set; }

        [StringLength(256)]
        public string Post_DriverVersion_7295F127_DC62_09C1_C6EC_A4815F4018FC { get; set; }

        [StringLength(256)]
        public string Pre_PhysicalLocationObject_7C772D13_2A5D_7067_BBA1_B45AFEFF87E4 { get; set; }

        [StringLength(256)]
        public string Post_PhysicalLocationObject_7C772D13_2A5D_7067_BBA1_B45AFEFF87E4 { get; set; }

        [StringLength(2000)]
        public string Pre_PrintMediaSupported_49DA217E_5C36_E03B_840F_A7D560255FC4 { get; set; }

        [StringLength(2000)]
        public string Post_PrintMediaSupported_49DA217E_5C36_E03B_840F_A7D560255FC4 { get; set; }

        [StringLength(2000)]
        public string Pre_PrintBinNames_C4BE635B_BD78_C43D_F50A_388EB326DF19 { get; set; }

        [StringLength(2000)]
        public string Post_PrintBinNames_C4BE635B_BD78_C43D_F50A_388EB326DF19 { get; set; }

        public int? Pre_PrintRate_AEFFA20B_D428_EEF8_FC90_832BF8DA3DD4 { get; set; }

        public int? Post_PrintRate_AEFFA20B_D428_EEF8_FC90_832BF8DA3DD4 { get; set; }

        [StringLength(2000)]
        public string Pre_DriverName_3DFC087B_EFB0_5E5D_7A16_DF655110914E { get; set; }

        [StringLength(2000)]
        public string Post_DriverName_3DFC087B_EFB0_5E5D_7A16_DF655110914E { get; set; }

        [StringLength(256)]
        public string Pre_ServerName_6C4FA196_42DF_A9E5_A04C_9DD2892B252D { get; set; }

        [StringLength(256)]
        public string Post_ServerName_6C4FA196_42DF_A9E5_A04C_9DD2892B252D { get; set; }

        [StringLength(1024)]
        public string Pre_OrganizationalUnit_23A87054_8ACE_50F4_0885_C960F76D9156 { get; set; }

        [StringLength(1024)]
        public string Post_OrganizationalUnit_23A87054_8ACE_50F4_0885_C960F76D9156 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_DistinguishedName_7719BD73_50A8_1776_FC8D_C6B6611A82C1 { get; set; }

        [StringLength(256)]
        public string Post_DistinguishedName_7719BD73_50A8_1776_FC8D_C6B6611A82C1 { get; set; }

        public int? Pre_PrintMaxXExtent_21C4E63D_1167_49CA_F233_43B5AFD9987F { get; set; }

        public int? Post_PrintMaxXExtent_21C4E63D_1167_49CA_F233_43B5AFD9987F { get; set; }

        [StringLength(2000)]
        public string Pre_Location_007BF140_0B9A_136D_D33F_42DDE5ABB617 { get; set; }

        [StringLength(2000)]
        public string Post_Location_007BF140_0B9A_136D_D33F_42DDE5ABB617 { get; set; }

        [StringLength(256)]
        public string Pre_PrintDuplexSupported_6DE09FD2_B41F_1CE1_925E_2A2775AC781D { get; set; }

        [StringLength(256)]
        public string Post_PrintDuplexSupported_6DE09FD2_B41F_1CE1_925E_2A2775AC781D { get; set; }

        [StringLength(256)]
        public string Pre_PrintKeepPrintedJobs_A0A1ACC4_BC21_31A9_2406_B85EBA6CC3C7 { get; set; }

        [StringLength(256)]
        public string Post_PrintKeepPrintedJobs_A0A1ACC4_BC21_31A9_2406_B85EBA6CC3C7 { get; set; }

        public int? Pre_PrintPagesPerMinute_D649CD2A_D470_644D_9ED6_AAFF0D6EB3BC { get; set; }

        public int? Post_PrintPagesPerMinute_D649CD2A_D470_644D_9ED6_AAFF0D6EB3BC { get; set; }

        [StringLength(256)]
        public string Pre_PrinterName_22B1A1AB_1B18_2CB9_D146_FCD0A12EC098 { get; set; }

        [StringLength(256)]
        public string Post_PrinterName_22B1A1AB_1B18_2CB9_D146_FCD0A12EC098 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
