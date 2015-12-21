namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SQLServer$DBEngine_Log")]
    public partial class MT_Microsoft_SQLServer_DBEngine_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_AgentName_69B79706_8AE1_470D_5FD7_0AAA7A126CCA { get; set; }

        [StringLength(256)]
        public string Post_AgentName_69B79706_8AE1_470D_5FD7_0AAA7A126CCA { get; set; }

        [StringLength(256)]
        public string Pre_ReplicationDistributionDatabase_AE7C4A17_B357_1C11_CD03_6688D0979A0C { get; set; }

        [StringLength(256)]
        public string Post_ReplicationDistributionDatabase_AE7C4A17_B357_1C11_CD03_6688D0979A0C { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_ServiceClusterName_942EE985_175D_E2E8_2E05_17173B216D59 { get; set; }

        [StringLength(256)]
        public string Post_ServiceClusterName_942EE985_175D_E2E8_2E05_17173B216D59 { get; set; }

        [StringLength(256)]
        public string Pre_Account_6751C840_3C4C_1D26_B77F_490ABC3850C1 { get; set; }

        [StringLength(256)]
        public string Post_Account_6751C840_3C4C_1D26_B77F_490ABC3850C1 { get; set; }

        [StringLength(256)]
        public string Pre_FullTextSearchServiceClusterName_434A3262_AAF7_E598_5F7A_904B7B174843 { get; set; }

        [StringLength(256)]
        public string Post_FullTextSearchServiceClusterName_434A3262_AAF7_E598_5F7A_904B7B174843 { get; set; }

        [StringLength(256)]
        public string Pre_MasterDatabaseLogLocation_61A38EAA_705C_70DB_76B2_F6749AFF5A6D { get; set; }

        [StringLength(256)]
        public string Post_MasterDatabaseLogLocation_61A38EAA_705C_70DB_76B2_F6749AFF5A6D { get; set; }

        [StringLength(256)]
        public string Pre_ErrorLogLocation_241F8AE3_D185_67D9_ACDD_9468B730931D { get; set; }

        [StringLength(256)]
        public string Post_ErrorLogLocation_241F8AE3_D185_67D9_ACDD_9468B730931D { get; set; }

        [StringLength(256)]
        public string Pre_ReplicationWorkingDirectory_D1995B7F_3193_A3E2_ABB5_1C43EB6CE705 { get; set; }

        [StringLength(256)]
        public string Post_ReplicationWorkingDirectory_D1995B7F_3193_A3E2_ABB5_1C43EB6CE705 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceName_B5502305_665D_0E02_18D6_4F0BCED0A3DE { get; set; }

        [StringLength(256)]
        public string Post_ServiceName_B5502305_665D_0E02_18D6_4F0BCED0A3DE { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_PerformanceCounterObject_D11FE38E_23AE_5A60_E92B_770CD68AB0D4 { get; set; }

        [StringLength(256)]
        public string Post_PerformanceCounterObject_D11FE38E_23AE_5A60_E92B_770CD68AB0D4 { get; set; }

        [StringLength(256)]
        public string Pre_InstallPath_AB44CC32_AF12_060A_6116_A2CD22E41411 { get; set; }

        [StringLength(256)]
        public string Post_InstallPath_AB44CC32_AF12_060A_6116_A2CD22E41411 { get; set; }

        [StringLength(256)]
        public string Pre_MasterDatabaseLocation_C63134F2_949D_AFBC_D855_A06753F75DD2 { get; set; }

        [StringLength(256)]
        public string Post_MasterDatabaseLocation_C63134F2_949D_AFBC_D855_A06753F75DD2 { get; set; }

        [StringLength(256)]
        public string Pre_AuthenticationMode_19A340F2_0F9F_CBF2_D5DA_48E9C81D1968 { get; set; }

        [StringLength(256)]
        public string Post_AuthenticationMode_19A340F2_0F9F_CBF2_D5DA_48E9C81D1968 { get; set; }

        [StringLength(256)]
        public string Pre_InstanceName_A68A1C86_3B63_5DE5_A6B7_6605E25C3CE1 { get; set; }

        [StringLength(256)]
        public string Post_InstanceName_A68A1C86_3B63_5DE5_A6B7_6605E25C3CE1 { get; set; }

        [StringLength(256)]
        public string Pre_AgentClusterName_9553AACA_0903_FEB2_3AC7_51C327C94D9E { get; set; }

        [StringLength(256)]
        public string Post_AgentClusterName_9553AACA_0903_FEB2_3AC7_51C327C94D9E { get; set; }

        [StringLength(256)]
        public string Pre_ServicePackVersion_D080B589_4456_5A6E_85CE_235A3B68840C { get; set; }

        [StringLength(256)]
        public string Post_ServicePackVersion_D080B589_4456_5A6E_85CE_235A3B68840C { get; set; }

        [StringLength(256)]
        public string Pre_Edition_C294089D_3FBF_002E_06D8_2FAB53D11788 { get; set; }

        [StringLength(256)]
        public string Post_Edition_C294089D_3FBF_002E_06D8_2FAB53D11788 { get; set; }

        [StringLength(256)]
        public string Pre_FullTextSearchServiceName_B1B1A15A_A7CE_0A79_6C5D_C20B79C8EA8D { get; set; }

        [StringLength(256)]
        public string Post_FullTextSearchServiceName_B1B1A15A_A7CE_0A79_6C5D_C20B79C8EA8D { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_EnableErrorReporting_B594C078_E8C2_B46F_4E5C_9B9991EFB138 { get; set; }

        [StringLength(256)]
        public string Post_EnableErrorReporting_B594C078_E8C2_B46F_4E5C_9B9991EFB138 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_ConnectionString_239AE8FB_36B6_4313_2085_3CEDE8EC17EB { get; set; }

        [StringLength(256)]
        public string Post_ConnectionString_239AE8FB_36B6_4313_2085_3CEDE8EC17EB { get; set; }

        [StringLength(256)]
        public string Pre_Version_F88DED9E_01CE_C201_1889_BF46DFC5CD68 { get; set; }

        [StringLength(256)]
        public string Post_Version_F88DED9E_01CE_C201_1889_BF46DFC5CD68 { get; set; }

        [StringLength(256)]
        public string Pre_Language_6836B9E7_D93D_71E4_E3AD_37FB27F13FF1 { get; set; }

        [StringLength(256)]
        public string Post_Language_6836B9E7_D93D_71E4_E3AD_37FB27F13FF1 { get; set; }

        [StringLength(256)]
        public string Pre_AuditLevel_A04C566A_6007_5D51_AF3C_1053C0ADC1A5 { get; set; }

        [StringLength(256)]
        public string Post_AuditLevel_A04C566A_6007_5D51_AF3C_1053C0ADC1A5 { get; set; }

        [StringLength(256)]
        public string Pre_Cluster_B404A336_2C09_68C7_DA29_0DE084222797 { get; set; }

        [StringLength(256)]
        public string Post_Cluster_B404A336_2C09_68C7_DA29_0DE084222797 { get; set; }

        [StringLength(256)]
        public string Pre_ToolsPath_0B49E70F_9177_6C3E_95C6_25237097BE6D { get; set; }

        [StringLength(256)]
        public string Post_ToolsPath_0B49E70F_9177_6C3E_95C6_25237097BE6D { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
