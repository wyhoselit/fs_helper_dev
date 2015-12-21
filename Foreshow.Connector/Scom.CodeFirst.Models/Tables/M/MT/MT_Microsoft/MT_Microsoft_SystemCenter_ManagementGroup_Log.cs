namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$ManagementGroup_Log")]
    public partial class MT_Microsoft_SystemCenter_ManagementGroup_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? Pre_ErrorReportingEnabled_369F9CA0_6046_DAB2_CAA2_E3D3D07BB7F3 { get; set; }

        public int? Post_ErrorReportingEnabled_369F9CA0_6046_DAB2_CAA2_E3D3D07BB7F3 { get; set; }

        [StringLength(256)]
        public string Pre_AvailabilitySchedule_0DB3A9F3_2891_A02B_E37B_9EFDAF3B35E6 { get; set; }

        [StringLength(256)]
        public string Post_AvailabilitySchedule_0DB3A9F3_2891_A02B_E37B_9EFDAF3B35E6 { get; set; }

        [StringLength(256)]
        public string Pre_OnlineProductKnowledgeUrl_2E977989_CAF2_CCF6_43D0_6C22188EC5F9 { get; set; }

        [StringLength(256)]
        public string Post_OnlineProductKnowledgeUrl_2E977989_CAF2_CCF6_43D0_6C22188EC5F9 { get; set; }

        [StringLength(256)]
        public string Pre_SDKServiceSCP_7344BCA0_DE25_6FB1_6198_C65B1CFFCA37 { get; set; }

        [StringLength(256)]
        public string Post_SDKServiceSCP_7344BCA0_DE25_6FB1_6198_C65B1CFFCA37 { get; set; }

        public bool? Pre_SendOperationalDataReports_41CC160D_C6EC_6579_7183_2C6AD4DC9094 { get; set; }

        public bool? Post_SendOperationalDataReports_41CC160D_C6EC_6579_7183_2C6AD4DC9094 { get; set; }

        [StringLength(256)]
        public string Pre_Id_2B189F92_85D5_9DE6_46D2_82339B06CFB0 { get; set; }

        [StringLength(256)]
        public string Post_Id_2B189F92_85D5_9DE6_46D2_82339B06CFB0 { get; set; }

        [StringLength(256)]
        public string Pre_SDKServerName_B7956422_FBF2_C1F4_96BD_41B96151008A { get; set; }

        [StringLength(256)]
        public string Post_SDKServerName_B7956422_FBF2_C1F4_96BD_41B96151008A { get; set; }

        public Guid? Pre_Priority_C75CD6B5_508A_DDE6_ECD0_EBC2434F5431 { get; set; }

        public Guid? Post_Priority_C75CD6B5_508A_DDE6_ECD0_EBC2434F5431 { get; set; }

        [StringLength(256)]
        public string Pre_RootHealthServiceSCP_4CC60658_B643_962C_3DDD_2118F756F41F { get; set; }

        [StringLength(256)]
        public string Post_RootHealthServiceSCP_4CC60658_B643_962C_3DDD_2118F756F41F { get; set; }

        [StringLength(256)]
        public string Pre_SQLServerName_43FB076F_7970_4C86_6DCA_8BD541F45E3A { get; set; }

        [StringLength(256)]
        public string Post_SQLServerName_43FB076F_7970_4C86_6DCA_8BD541F45E3A { get; set; }

        public int? Pre_CommunicationPort_2EFD4CF9_4912_0231_817D_F0246DC3DC95 { get; set; }

        public int? Post_CommunicationPort_2EFD4CF9_4912_0231_817D_F0246DC3DC95 { get; set; }

        public bool? Pre_IsBusinessService_B6DE4F73_1D1D_2097_F7E6_1E1C80AE1492 { get; set; }

        public bool? Post_IsBusinessService_B6DE4F73_1D1D_2097_F7E6_1E1C80AE1492 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? Pre_ErrorReportingQueuingEnabled_B3075860_37A0_3099_2832_4949B1C7FB37 { get; set; }

        public int? Post_ErrorReportingQueuingEnabled_B3075860_37A0_3099_2832_4949B1C7FB37 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceDescription_581483BC_0B32_2063_5D51_AD4F6B814175 { get; set; }

        [StringLength(256)]
        public string Post_ServiceDescription_581483BC_0B32_2063_5D51_AD4F6B814175 { get; set; }

        [StringLength(256)]
        public string Pre_Name_4C9109CF_941F_F40F_EF7A_1041F5A09F77 { get; set; }

        [StringLength(256)]
        public string Post_Name_4C9109CF_941F_F40F_EF7A_1041F5A09F77 { get; set; }

        [StringLength(256)]
        public string Pre_OwnedByOrganization_489FFC8D_DE2D_3424_EF85_456834AF940E { get; set; }

        [StringLength(256)]
        public string Post_OwnedByOrganization_489FFC8D_DE2D_3424_EF85_456834AF940E { get; set; }

        public bool? Pre_CEIPEnabled_BFCBAACE_81D9_A207_A781_7D737AC01FE2 { get; set; }

        public bool? Post_CEIPEnabled_BFCBAACE_81D9_A207_A781_7D737AC01FE2 { get; set; }

        [StringLength(256)]
        public string Pre_BusinessDetailedDescription_BBB19438_4A6A_24C5_B38C_682B19230A96 { get; set; }

        [StringLength(256)]
        public string Post_BusinessDetailedDescription_BBB19438_4A6A_24C5_B38C_682B19230A96 { get; set; }

        [StringLength(256)]
        public string Pre_OperationalDatabaseName_FD672E61_8C4D_F7D8_E1ED_CD5C12F1602F { get; set; }

        [StringLength(256)]
        public string Post_OperationalDatabaseName_FD672E61_8C4D_F7D8_E1ED_CD5C12F1602F { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public int? Pre_TierTimeDifferenceThreshold_973899B7_E9E1_A5C2_CCD0_7D87F3FF8736 { get; set; }

        public int? Post_TierTimeDifferenceThreshold_973899B7_E9E1_A5C2_CCD0_7D87F3FF8736 { get; set; }

        public int? Pre_AlertAutoResolvePeriod_B8513A61_92F3_8E6C_E179_AB0FECE2FDF9 { get; set; }

        public int? Post_AlertAutoResolvePeriod_B8513A61_92F3_8E6C_E179_AB0FECE2FDF9 { get; set; }

        public int? Pre_HealthyAlertAutoResolvePeriod_06F88E3F_2E92_FD90_A9F6_8CD18E16219A { get; set; }

        public int? Post_HealthyAlertAutoResolvePeriod_06F88E3F_2E92_FD90_A9F6_8CD18E16219A { get; set; }

        public Guid? Pre_Status_0689C997_03F2_83DE_C0E7_FB8E18574552 { get; set; }

        public Guid? Post_Status_0689C997_03F2_83DE_C0E7_FB8E18574552 { get; set; }

        public Guid? Pre_Classification_EE738100_A25A_F850_7195_ADBD21E8D019 { get; set; }

        public Guid? Post_Classification_EE738100_A25A_F850_7195_ADBD21E8D019 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
