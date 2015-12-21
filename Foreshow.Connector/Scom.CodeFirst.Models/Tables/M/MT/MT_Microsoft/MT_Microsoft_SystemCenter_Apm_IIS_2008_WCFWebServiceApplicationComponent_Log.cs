namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Apm$IIS$2008$WCFWebServiceApplicationComponent_Log")]
    public partial class MT_Microsoft_SystemCenter_Apm_IIS_2008_WCFWebServiceApplicationComponent_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public double? Pre_PerformanceRateMonitorThreshold_42A63080_CD1C_390B_83E0_2FE4D5B56972 { get; set; }

        public double? Post_PerformanceRateMonitorThreshold_42A63080_CD1C_390B_83E0_2FE4D5B56972 { get; set; }

        public string Pre_Resources_7A483AAC_5147_93A9_F149_CF2038E71F8F { get; set; }

        public string Post_Resources_7A483AAC_5147_93A9_F149_CF2038E71F8F { get; set; }

        public bool? Pre_AppFailureAlerts_2BC2E09A_7A96_14D4_D046_E498A02F7474 { get; set; }

        public bool? Post_AppFailureAlerts_2BC2E09A_7A96_14D4_D046_E498A02F7474 { get; set; }

        public int? Pre_PerformanceRateMonitorInterval_B23EB017_216A_B9D6_596E_AFD5B0B54954 { get; set; }

        public int? Post_PerformanceRateMonitorInterval_B23EB017_216A_B9D6_596E_AFD5B0B54954 { get; set; }

        public bool? Pre_PerformanceRateMonitorEnabled_115D3358_7A65_A92B_757F_B6B96B91B9F2 { get; set; }

        public bool? Post_PerformanceRateMonitorEnabled_115D3358_7A65_A92B_757F_B6B96B91B9F2 { get; set; }

        public Guid? Pre_MonitoringComputerGroup_B969C3F2_B76A_37DC_8387_3F9405A1DDEA { get; set; }

        public Guid? Post_MonitoringComputerGroup_B969C3F2_B76A_37DC_8387_3F9405A1DDEA { get; set; }

        public int? Pre_ExceptionRateMonitorInterval_767F6674_D46D_A888_A97F_493A55B1FFB9 { get; set; }

        public int? Post_ExceptionRateMonitorInterval_767F6674_D46D_A888_A97F_493A55B1FFB9 { get; set; }

        public string Pre_ExceptionTrackings_1BC403B6_3D26_AE64_8B1E_55265FFAD103 { get; set; }

        public string Post_ExceptionTrackings_1BC403B6_3D26_AE64_8B1E_55265FFAD103 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? Pre_SensitivityThreshold_B0CC9E1F_01E5_4018_B12F_FA965376599F { get; set; }

        public int? Post_SensitivityThreshold_B0CC9E1F_01E5_4018_B12F_FA965376599F { get; set; }

        public string Pre_Namespaces_EC8DEA64_101D_521B_B479_F66EC0C744FC { get; set; }

        public string Post_Namespaces_EC8DEA64_101D_521B_B479_F66EC0C744FC { get; set; }

        public bool? Pre_CollectAllExceptions_DF60F3EB_1E50_0878_E8E3_B9D8CCCD14A4 { get; set; }

        public bool? Post_CollectAllExceptions_DF60F3EB_1E50_0878_E8E3_B9D8CCCD14A4 { get; set; }

        public int? Pre_AvgRequestTimeMonitorInterval_3D4F3F99_B488_DCD2_91C2_B3EB741D97DA { get; set; }

        public int? Post_AvgRequestTimeMonitorInterval_3D4F3F99_B488_DCD2_91C2_B3EB741D97DA { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public int? Pre_AvgRequestTimeMonitorThreshold_B489D9D1_D3A0_E35A_4B6A_1ADFC6499F86 { get; set; }

        public int? Post_AvgRequestTimeMonitorThreshold_B489D9D1_D3A0_E35A_4B6A_1ADFC6499F86 { get; set; }

        public bool? Pre_AvgRequestTimeMonitorEnabled_C99A8BD9_7111_36AB_2160_E1788BCC2B68 { get; set; }

        public bool? Post_AvgRequestTimeMonitorEnabled_C99A8BD9_7111_36AB_2160_E1788BCC2B68 { get; set; }

        [StringLength(256)]
        public string Pre_ApplicationName_6D56072B_DFE1_44F4_83AA_146329F5A52F { get; set; }

        [StringLength(256)]
        public string Post_ApplicationName_6D56072B_DFE1_44F4_83AA_146329F5A52F { get; set; }

        public bool? Pre_SecurityAlerts_2561C4B2_C0D6_FE95_B64E_1D44B2FB9B5B { get; set; }

        public bool? Post_SecurityAlerts_2561C4B2_C0D6_FE95_B64E_1D44B2FB9B5B { get; set; }

        public int? Pre_PerformanceThreshold_F009C9B2_05F1_9235_26AB_72ACF1E6B26C { get; set; }

        public int? Post_PerformanceThreshold_F009C9B2_05F1_9235_26AB_72ACF1E6B26C { get; set; }

        public bool? Pre_PerformanceAlerts_D8C602FA_FFD9_5887_5BF4_9F5B6645CCE5 { get; set; }

        public bool? Post_PerformanceAlerts_D8C602FA_FFD9_5887_5BF4_9F5B6645CCE5 { get; set; }

        public double? Pre_ExceptionRateMonitorThreshold_780A42E7_87BC_9B00_88A5_9FB4B1857693 { get; set; }

        public double? Post_ExceptionRateMonitorThreshold_780A42E7_87BC_9B00_88A5_9FB4B1857693 { get; set; }

        public string Pre_ExceptionHandlers_882C45F8_9417_9EE6_2A4F_2C51958DD9BA { get; set; }

        public string Post_ExceptionHandlers_882C45F8_9417_9EE6_2A4F_2C51958DD9BA { get; set; }

        public bool? Pre_ExceptionRateMonitorEnabled_7261DA36_3004_68E4_20CA_4EFE375DFF72 { get; set; }

        public bool? Post_ExceptionRateMonitorEnabled_7261DA36_3004_68E4_20CA_4EFE375DFF72 { get; set; }

        public bool? Pre_ConnectivityAlerts_B0EF20EE_EBC5_EAE3_0817_670C2B6B2EB5 { get; set; }

        public bool? Post_ConnectivityAlerts_B0EF20EE_EBC5_EAE3_0817_670C2B6B2EB5 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
