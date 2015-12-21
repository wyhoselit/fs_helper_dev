namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Apm$WcfApplicationMethodTransactionRole_Log")]
    public partial class MT_Microsoft_SystemCenter_Apm_WcfApplicationMethodTransactionRole_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? Pre_AvgRequestTimeMonitorEnabled_91FBBEEB_24F1_63D8_5023_C9A9047B86A9 { get; set; }

        public bool? Post_AvgRequestTimeMonitorEnabled_91FBBEEB_24F1_63D8_5023_C9A9047B86A9 { get; set; }

        public bool? Pre_AppFailureAlerts_E8580C9F_53A7_FB46_4221_B86D854B8E2C { get; set; }

        public bool? Post_AppFailureAlerts_E8580C9F_53A7_FB46_4221_B86D854B8E2C { get; set; }

        [StringLength(2084)]
        public string Pre_WebServiceName_1CE7B083_60B8_3A9F_0EB7_BE79A9BD2469 { get; set; }

        [StringLength(2084)]
        public string Post_WebServiceName_1CE7B083_60B8_3A9F_0EB7_BE79A9BD2469 { get; set; }

        public int? Pre_SensitivityThreshold_F5F8851F_DF5F_BD57_59C3_0CDCF20DFDAB { get; set; }

        public int? Post_SensitivityThreshold_F5F8851F_DF5F_BD57_59C3_0CDCF20DFDAB { get; set; }

        public double? Pre_PerformanceRateMonitorThreshold_10283AD4_809C_3B66_8659_8B79816E9928 { get; set; }

        public double? Post_PerformanceRateMonitorThreshold_10283AD4_809C_3B66_8659_8B79816E9928 { get; set; }

        public bool? Pre_PerformanceAlerts_D111DFA5_7B0F_7EAD_36BB_EAC1D8A18E27 { get; set; }

        public bool? Post_PerformanceAlerts_D111DFA5_7B0F_7EAD_36BB_EAC1D8A18E27 { get; set; }

        public bool? Pre_SecurityAlerts_9B4F88C1_CB3E_D33D_E06D_6F220D6A1546 { get; set; }

        public bool? Post_SecurityAlerts_9B4F88C1_CB3E_D33D_E06D_6F220D6A1546 { get; set; }

        [StringLength(256)]
        public string Pre_TransactionName_D55C57A4_E5F7_7F71_492B_4E3752102112 { get; set; }

        [StringLength(256)]
        public string Post_TransactionName_D55C57A4_E5F7_7F71_492B_4E3752102112 { get; set; }

        public bool? Pre_ConnectivityAlerts_0A6B2A72_6977_5577_8145_AD283AE5B3C8 { get; set; }

        public bool? Post_ConnectivityAlerts_0A6B2A72_6977_5577_8145_AD283AE5B3C8 { get; set; }

        public int? Pre_PerformanceRateMonitorInterval_92B088DF_EC3C_042D_402E_15A1EC15EF5F { get; set; }

        public int? Post_PerformanceRateMonitorInterval_92B088DF_EC3C_042D_402E_15A1EC15EF5F { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? Pre_ExceptionRateMonitorInterval_CD8231FC_A4B8_1214_2824_32F03F9CED7A { get; set; }

        public int? Post_ExceptionRateMonitorInterval_CD8231FC_A4B8_1214_2824_32F03F9CED7A { get; set; }

        public int? Pre_PerformanceThreshold_FBA7846D_1493_7699_109E_39FE18DB9E6E { get; set; }

        public int? Post_PerformanceThreshold_FBA7846D_1493_7699_109E_39FE18DB9E6E { get; set; }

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

        [StringLength(256)]
        public string Pre_WebServiceMethod_BB8B85E1_97B3_8D68_220B_E27E4D80CF68 { get; set; }

        [StringLength(256)]
        public string Post_WebServiceMethod_BB8B85E1_97B3_8D68_220B_E27E4D80CF68 { get; set; }

        public bool? Pre_PerformanceRateMonitorEnabled_FB710B57_5DCD_C59B_B246_983FE81921E9 { get; set; }

        public bool? Post_PerformanceRateMonitorEnabled_FB710B57_5DCD_C59B_B246_983FE81921E9 { get; set; }

        public int? Pre_AvgRequestTimeMonitorThreshold_B28E9358_78A8_9F3D_CF7B_C8A98149D7D2 { get; set; }

        public int? Post_AvgRequestTimeMonitorThreshold_B28E9358_78A8_9F3D_CF7B_C8A98149D7D2 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
