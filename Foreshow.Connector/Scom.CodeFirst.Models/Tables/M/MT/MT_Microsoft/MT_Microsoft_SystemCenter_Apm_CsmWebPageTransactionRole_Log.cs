namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Apm$CsmWebPageTransactionRole_Log")]
    public partial class MT_Microsoft_SystemCenter_Apm_CsmWebPageTransactionRole_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public bool? Pre_ExceptionAlerts_2A884427_54BC_6688_4527_29CD8F4EE23D { get; set; }

        public bool? Post_ExceptionAlerts_2A884427_54BC_6688_4527_29CD8F4EE23D { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? Pre_AvgRequestTimeMonitorEnabled_91FBBEEB_24F1_63D8_5023_C9A9047B86A9 { get; set; }

        public bool? Post_AvgRequestTimeMonitorEnabled_91FBBEEB_24F1_63D8_5023_C9A9047B86A9 { get; set; }

        public double? Pre_PerformanceRateMonitorThreshold_10283AD4_809C_3B66_8659_8B79816E9928 { get; set; }

        public double? Post_PerformanceRateMonitorThreshold_10283AD4_809C_3B66_8659_8B79816E9928 { get; set; }

        public bool? Pre_PerformanceAlerts_8A09C2A4_A24F_696F_8814_CD7271EA36AB { get; set; }

        public bool? Post_PerformanceAlerts_8A09C2A4_A24F_696F_8814_CD7271EA36AB { get; set; }

        public int? Pre_SensitivityThreshold_1EC4CF49_EFF7_AEA9_8616_65F5EFB6CB4E { get; set; }

        public int? Post_SensitivityThreshold_1EC4CF49_EFF7_AEA9_8616_65F5EFB6CB4E { get; set; }

        [StringLength(256)]
        public string Pre_TransactionName_D55C57A4_E5F7_7F71_492B_4E3752102112 { get; set; }

        [StringLength(256)]
        public string Post_TransactionName_D55C57A4_E5F7_7F71_492B_4E3752102112 { get; set; }

        public int? Pre_PerformanceRateMonitorInterval_92B088DF_EC3C_042D_402E_15A1EC15EF5F { get; set; }

        public int? Post_PerformanceRateMonitorInterval_92B088DF_EC3C_042D_402E_15A1EC15EF5F { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? Pre_ExceptionRateMonitorInterval_CD8231FC_A4B8_1214_2824_32F03F9CED7A { get; set; }

        public int? Post_ExceptionRateMonitorInterval_CD8231FC_A4B8_1214_2824_32F03F9CED7A { get; set; }

        public int? Pre_PageLoadThreshold_3891F7D1_92C0_87C4_947F_F2390310195C { get; set; }

        public int? Post_PageLoadThreshold_3891F7D1_92C0_87C4_947F_F2390310195C { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public bool? Pre_ExceptionRateMonitorEnabled_20F36EB7_7465_444F_BA09_DDE1E7BFB182 { get; set; }

        public bool? Post_ExceptionRateMonitorEnabled_20F36EB7_7465_444F_BA09_DDE1E7BFB182 { get; set; }

        public int? Pre_AvgRequestTimeMonitorInterval_4F3C422D_EB90_9804_B5A7_EAC4F5F3F606 { get; set; }

        public int? Post_AvgRequestTimeMonitorInterval_4F3C422D_EB90_9804_B5A7_EAC4F5F3F606 { get; set; }

        public double? Pre_ExceptionRateMonitorThreshold_0A685C28_8406_64EE_ACCD_9556DCF510E1 { get; set; }

        public double? Post_ExceptionRateMonitorThreshold_0A685C28_8406_64EE_ACCD_9556DCF510E1 { get; set; }

        [StringLength(512)]
        public string Pre_PageName_EFA0DA87_407D_A2F8_1B2E_E79931C5C533 { get; set; }

        [StringLength(512)]
        public string Post_PageName_EFA0DA87_407D_A2F8_1B2E_E79931C5C533 { get; set; }

        public bool? Pre_PerformanceRateMonitorEnabled_FB710B57_5DCD_C59B_B246_983FE81921E9 { get; set; }

        public bool? Post_PerformanceRateMonitorEnabled_FB710B57_5DCD_C59B_B246_983FE81921E9 { get; set; }

        public int? Pre_AvgRequestTimeMonitorThreshold_B28E9358_78A8_9F3D_CF7B_C8A98149D7D2 { get; set; }

        public int? Post_AvgRequestTimeMonitorThreshold_B28E9358_78A8_9F3D_CF7B_C8A98149D7D2 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
