namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$ManagementGroup")]
    public partial class MT_Microsoft_SystemCenter_ManagementGroup
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? ErrorReportingEnabled_369F9CA0_6046_DAB2_CAA2_E3D3D07BB7F3 { get; set; }

        [StringLength(256)]
        public string AvailabilitySchedule_0DB3A9F3_2891_A02B_E37B_9EFDAF3B35E6 { get; set; }

        [StringLength(256)]
        public string OnlineProductKnowledgeUrl_2E977989_CAF2_CCF6_43D0_6C22188EC5F9 { get; set; }

        [StringLength(256)]
        public string SDKServiceSCP_7344BCA0_DE25_6FB1_6198_C65B1CFFCA37 { get; set; }

        public bool? SendOperationalDataReports_41CC160D_C6EC_6579_7183_2C6AD4DC9094 { get; set; }

        [StringLength(256)]
        public string Id_2B189F92_85D5_9DE6_46D2_82339B06CFB0 { get; set; }

        [StringLength(256)]
        public string SDKServerName_B7956422_FBF2_C1F4_96BD_41B96151008A { get; set; }

        public Guid? Priority_C75CD6B5_508A_DDE6_ECD0_EBC2434F5431 { get; set; }

        [StringLength(256)]
        public string RootHealthServiceSCP_4CC60658_B643_962C_3DDD_2118F756F41F { get; set; }

        [StringLength(256)]
        public string SQLServerName_43FB076F_7970_4C86_6DCA_8BD541F45E3A { get; set; }

        public int? CommunicationPort_2EFD4CF9_4912_0231_817D_F0246DC3DC95 { get; set; }

        public bool? IsBusinessService_B6DE4F73_1D1D_2097_F7E6_1E1C80AE1492 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? ErrorReportingQueuingEnabled_B3075860_37A0_3099_2832_4949B1C7FB37 { get; set; }

        [StringLength(256)]
        public string ServiceDescription_581483BC_0B32_2063_5D51_AD4F6B814175 { get; set; }

        [StringLength(256)]
        public string Name_4C9109CF_941F_F40F_EF7A_1041F5A09F77 { get; set; }

        [StringLength(256)]
        public string OwnedByOrganization_489FFC8D_DE2D_3424_EF85_456834AF940E { get; set; }

        public bool? CEIPEnabled_BFCBAACE_81D9_A207_A781_7D737AC01FE2 { get; set; }

        [StringLength(256)]
        public string BusinessDetailedDescription_BBB19438_4A6A_24C5_B38C_682B19230A96 { get; set; }

        [StringLength(256)]
        public string OperationalDatabaseName_FD672E61_8C4D_F7D8_E1ED_CD5C12F1602F { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public int? TierTimeDifferenceThreshold_973899B7_E9E1_A5C2_CCD0_7D87F3FF8736 { get; set; }

        public int? AlertAutoResolvePeriod_B8513A61_92F3_8E6C_E179_AB0FECE2FDF9 { get; set; }

        public int? HealthyAlertAutoResolvePeriod_06F88E3F_2E92_FD90_A9F6_8CD18E16219A { get; set; }

        public Guid? Status_0689C997_03F2_83DE_C0E7_FB8E18574552 { get; set; }

        public Guid? Classification_EE738100_A25A_F850_7195_ADBD21E8D019 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
