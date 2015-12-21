namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$Server_Log")]
    public partial class MT_Dell_Server_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_AddOMSAURL1_8EF435B7_C4FB_B552_B357_275D21FDC762 { get; set; }

        [StringLength(256)]
        public string Post_AddOMSAURL1_8EF435B7_C4FB_B552_B357_275D21FDC762 { get; set; }

        [StringLength(256)]
        public string Pre_OperatingSystemVersion_8F9C99A5_7940_8D55_AF22_5733E3DD9C44 { get; set; }

        [StringLength(256)]
        public string Post_OperatingSystemVersion_8F9C99A5_7940_8D55_AF22_5733E3DD9C44 { get; set; }

        [StringLength(256)]
        public string Pre_ServerGeneration_7BD94D74_A4C2_A11F_60E6_E94178E36E03 { get; set; }

        [StringLength(256)]
        public string Post_ServerGeneration_7BD94D74_A4C2_A11F_60E6_E94178E36E03 { get; set; }

        [StringLength(256)]
        public string Pre_HostName_8F56E2EC_D595_009D_1F60_1B70E72C7547 { get; set; }

        [StringLength(256)]
        public string Post_HostName_8F56E2EC_D595_009D_1F60_1B70E72C7547 { get; set; }

        [StringLength(256)]
        public string Pre_RemoteSettings_1CB96768_02B2_B3A4_3D10_89012AB839F1 { get; set; }

        [StringLength(256)]
        public string Post_RemoteSettings_1CB96768_02B2_B3A4_3D10_89012AB839F1 { get; set; }

        [StringLength(256)]
        public string Pre_BoardPartNumber_ED4CFF90_072B_DC67_FAEF_30C0206A409E { get; set; }

        [StringLength(256)]
        public string Post_BoardPartNumber_ED4CFF90_072B_DC67_FAEF_30C0206A409E { get; set; }

        [StringLength(256)]
        public string Pre_AddOMSAURL4_7AD178B2_4C38_FA23_CD3F_58ECD84147BA { get; set; }

        [StringLength(256)]
        public string Post_AddOMSAURL4_7AD178B2_4C38_FA23_CD3F_58ECD84147BA { get; set; }

        [StringLength(256)]
        public string Pre_BIOSVersion_001FF611_7498_30F3_6B82_F62DC67D0DEE { get; set; }

        [StringLength(256)]
        public string Post_BIOSVersion_001FF611_7498_30F3_6B82_F62DC67D0DEE { get; set; }

        [StringLength(256)]
        public string Pre_Model_80409048_6DA2_218C_9487_BA06544DDB13 { get; set; }

        [StringLength(256)]
        public string Post_Model_80409048_6DA2_218C_9487_BA06544DDB13 { get; set; }

        [StringLength(256)]
        public string Pre_OMSAURL_CC2C6763_0C2A_505B_E3DA_DAC211A6C570 { get; set; }

        [StringLength(256)]
        public string Post_OMSAURL_CC2C6763_0C2A_505B_E3DA_DAC211A6C570 { get; set; }

        [StringLength(256)]
        public string Pre_UID_13146A0F_BAF2_6D95_6F4D_976B40AD1DFB { get; set; }

        [StringLength(256)]
        public string Post_UID_13146A0F_BAF2_6D95_6F4D_976B40AD1DFB { get; set; }

        [StringLength(256)]
        public string Pre_ServerIPAddress_22B6D01C_B86E_75C3_AA73_095420D0A11B { get; set; }

        [StringLength(256)]
        public string Post_ServerIPAddress_22B6D01C_B86E_75C3_AA73_095420D0A11B { get; set; }

        [StringLength(256)]
        public string Pre_RemoteAccessIP_A6BDDF73_8BD4_286B_33C4_069138343064 { get; set; }

        [StringLength(256)]
        public string Post_RemoteAccessIP_A6BDDF73_8BD4_286B_33C4_069138343064 { get; set; }

        [StringLength(256)]
        public string Pre_ExpressServiceCode_3BF9D14A_174A_3BAD_2CEF_EB795E4BC6C7 { get; set; }

        [StringLength(256)]
        public string Post_ExpressServiceCode_3BF9D14A_174A_3BAD_2CEF_EB795E4BC6C7 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_HostedMgmtServer_32D687BA_FE78_690E_7499_2EB9B19D3A1F { get; set; }

        [StringLength(256)]
        public string Post_HostedMgmtServer_32D687BA_FE78_690E_7499_2EB9B19D3A1F { get; set; }

        [StringLength(256)]
        public string Pre_ChassisServiceTag_5CA231EA_45F4_68E7_3A01_D6A33A6CDB33 { get; set; }

        [StringLength(256)]
        public string Post_ChassisServiceTag_5CA231EA_45F4_68E7_3A01_D6A33A6CDB33 { get; set; }

        [StringLength(256)]
        public string Pre_OperatingSystem_65351BC9_7F45_5B40_AD41_09CA064FA457 { get; set; }

        [StringLength(256)]
        public string Post_OperatingSystem_65351BC9_7F45_5B40_AD41_09CA064FA457 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceTag_37F2D226_082C_B9F3_9591_9C408B9F2900 { get; set; }

        [StringLength(256)]
        public string Post_ServiceTag_37F2D226_082C_B9F3_9591_9C408B9F2900 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_AddOMSAURL2_E4DD4288_6ABD_8F29_44B9_9C20692CF1A6 { get; set; }

        [StringLength(256)]
        public string Post_AddOMSAURL2_E4DD4288_6ABD_8F29_44B9_9C20692CF1A6 { get; set; }

        [StringLength(256)]
        public string Pre_AssetTag_0B19716D_260E_7DB1_5B8D_5F748E03A9D5 { get; set; }

        [StringLength(256)]
        public string Post_AssetTag_0B19716D_260E_7DB1_5B8D_5F748E03A9D5 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_AddOMSAURL3_022AB763_897D_3C13_D3DD_F6A275D4D078 { get; set; }

        [StringLength(256)]
        public string Post_AddOMSAURL3_022AB763_897D_3C13_D3DD_F6A275D4D078 { get; set; }

        [StringLength(256)]
        public string Pre_OMSAVersion_D5E46D3A_7692_02A6_2DEF_CEEF37A9A547 { get; set; }

        [StringLength(256)]
        public string Post_OMSAVersion_D5E46D3A_7692_02A6_2DEF_CEEF37A9A547 { get; set; }

        [StringLength(256)]
        public string Pre_TotalMemory_10C8F4B3_8E39_8884_C87E_16A2F5F6AE9C { get; set; }

        [StringLength(256)]
        public string Post_TotalMemory_10C8F4B3_8E39_8884_C87E_16A2F5F6AE9C { get; set; }

        [StringLength(256)]
        public string Pre_RACURL_688DE67B_4076_7227_839D_D8D60AE087F5 { get; set; }

        [StringLength(256)]
        public string Post_RACURL_688DE67B_4076_7227_839D_D8D60AE087F5 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
