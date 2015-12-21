namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$InternetInformationServices$2008$WebSite_Log")]
    public partial class MT_Microsoft_Windows_InternetInformationServices_2008_WebSite_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public int? Pre_MaxConnections_950722F9_72F7_4810_B1BF_CB3677FF6FF9 { get; set; }

        public int? Post_MaxConnections_950722F9_72F7_4810_B1BF_CB3677FF6FF9 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(255)]
        public string Pre_Description_7FEEF780_F4BD_AF93_ED3F_F026EEAAEAEA { get; set; }

        [StringLength(255)]
        public string Post_Description_7FEEF780_F4BD_AF93_ED3F_F026EEAAEAEA { get; set; }

        [StringLength(255)]
        public string Pre_Path_21E71E34_E24F_B3EC_B0EB_4670B79C9382 { get; set; }

        [StringLength(255)]
        public string Post_Path_21E71E34_E24F_B3EC_B0EB_4670B79C9382 { get; set; }

        public bool? Pre_StartAutomatically_78C3D4A2_451A_FAAD_5CD6_3B84D8578BAF { get; set; }

        public bool? Post_StartAutomatically_78C3D4A2_451A_FAAD_5CD6_3B84D8578BAF { get; set; }

        [StringLength(255)]
        public string Pre_AnonymousUsername_1FD1AEAA_7EE7_9537_DBBC_D80FD2327BD3 { get; set; }

        [StringLength(255)]
        public string Post_AnonymousUsername_1FD1AEAA_7EE7_9537_DBBC_D80FD2327BD3 { get; set; }

        [StringLength(255)]
        public string Pre_SiteID_4FAF92F9_9DB4_CAE8_F1E9_CFA1D533A3AD { get; set; }

        [StringLength(255)]
        public string Post_SiteID_4FAF92F9_9DB4_CAE8_F1E9_CFA1D533A3AD { get; set; }

        [StringLength(255)]
        public string Pre_ApplicationPoolName_6E86CB21_23B8_FABE_F5BC_9D25D8372FC4 { get; set; }

        [StringLength(255)]
        public string Post_ApplicationPoolName_6E86CB21_23B8_FABE_F5BC_9D25D8372FC4 { get; set; }

        [StringLength(255)]
        public string Pre_LogFileDirectory_0499BCD1_1959_14CC_AEB8_0A5CC9AC09D3 { get; set; }

        [StringLength(255)]
        public string Post_LogFileDirectory_0499BCD1_1959_14CC_AEB8_0A5CC9AC09D3 { get; set; }

        public bool? Pre_AllowKeepAlive_CB3CEA7E_AEAF_D4FC_75A4_086B67D84874 { get; set; }

        public bool? Post_AllowKeepAlive_CB3CEA7E_AEAF_D4FC_75A4_086B67D84874 { get; set; }

        public bool? Pre_FailedRequestTracingEnabled_5BF85103_872A_F10E_FDA2_4100A9E86A51 { get; set; }

        public bool? Post_FailedRequestTracingEnabled_5BF85103_872A_F10E_FDA2_4100A9E86A51 { get; set; }

        public bool? Pre_CacheISAPI_D5BE6C41_4477_FEDF_3846_6903C1E8DCDB { get; set; }

        public bool? Post_CacheISAPI_D5BE6C41_4477_FEDF_3846_6903C1E8DCDB { get; set; }

        [StringLength(255)]
        public string Pre_ID_14FAE2F5_2AE2_13CC_511F_0DB313D98F7E { get; set; }

        [StringLength(255)]
        public string Post_ID_14FAE2F5_2AE2_13CC_511F_0DB313D98F7E { get; set; }

        [StringLength(255)]
        public string Pre_URL_37D4519B_66C3_04E9_4DAA_501B4DD223CB { get; set; }

        [StringLength(255)]
        public string Post_URL_37D4519B_66C3_04E9_4DAA_501B4DD223CB { get; set; }

        public int? Pre_LogFileType_225A3B0D_83C2_1464_86E7_ADFD092FDD4F { get; set; }

        public int? Post_LogFileType_225A3B0D_83C2_1464_86E7_ADFD092FDD4F { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(255)]
        public string Pre_FailedRequestTracingDirectory_07113E48_D32F_3427_C0A4_9A0BBEBC58D5 { get; set; }

        [StringLength(255)]
        public string Post_FailedRequestTracingDirectory_07113E48_D32F_3427_C0A4_9A0BBEBC58D5 { get; set; }

        public bool? Pre_BITS_0E0D7F47_7A5E_C2D5_4C0F_040039EB16BD { get; set; }

        public bool? Post_BITS_0E0D7F47_7A5E_C2D5_4C0F_040039EB16BD { get; set; }

        public int? Pre_ConnectionTimeout_908EC637_A565_AAA1_6B2B_EAF583225F5D { get; set; }

        public int? Post_ConnectionTimeout_908EC637_A565_AAA1_6B2B_EAF583225F5D { get; set; }

        public bool? Pre_LoggingEnabled_4C890BD5_BB42_71D3_0E1F_2B81D7F4D533 { get; set; }

        public bool? Post_LoggingEnabled_4C890BD5_BB42_71D3_0E1F_2B81D7F4D533 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(255)]
        public string Pre_PerfCounterInstance_3ED48D56_FC50_2095_36CF_E234A8364EB8 { get; set; }

        [StringLength(255)]
        public string Post_PerfCounterInstance_3ED48D56_FC50_2095_36CF_E234A8364EB8 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public int? Pre_MaximumBandwidth_99AF2097_DAAC_0E53_7DB4_2E6783F716E5 { get; set; }

        public int? Post_MaximumBandwidth_99AF2097_DAAC_0E53_7DB4_2E6783F716E5 { get; set; }

        [StringLength(255)]
        public string Pre_SecureBindings_2E74C8E2_10D2_C660_8830_8E5FCB89370B { get; set; }

        [StringLength(255)]
        public string Post_SecureBindings_2E74C8E2_10D2_C660_8830_8E5FCB89370B { get; set; }

        [StringLength(255)]
        public string Pre_LogFilePattern_F9010406_C764_2177_AF04_7BAA557EA565 { get; set; }

        [StringLength(255)]
        public string Post_LogFilePattern_F9010406_C764_2177_AF04_7BAA557EA565 { get; set; }

        [StringLength(255)]
        public string Pre_ServerBindings_D7395056_0D1D_173F_8422_9CE9F7639D13 { get; set; }

        [StringLength(255)]
        public string Post_ServerBindings_D7395056_0D1D_173F_8422_9CE9F7639D13 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
