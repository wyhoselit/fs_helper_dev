namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Apm$CsmWebApplicationComponent_Log")]
    public partial class MT_Microsoft_SystemCenter_Apm_CsmWebApplicationComponent_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public double? Pre_PerformanceRateMonitorThreshold_42A63080_CD1C_390B_83E0_2FE4D5B56972 { get; set; }

        public double? Post_PerformanceRateMonitorThreshold_42A63080_CD1C_390B_83E0_2FE4D5B56972 { get; set; }

        public string Pre_IPHeaders_D7CB13D4_999C_21AE_9250_4A92844F2D73 { get; set; }

        public string Post_IPHeaders_D7CB13D4_999C_21AE_9250_4A92844F2D73 { get; set; }

        public int? Pre_PerformanceRateMonitorInterval_B23EB017_216A_B9D6_596E_AFD5B0B54954 { get; set; }

        public int? Post_PerformanceRateMonitorInterval_B23EB017_216A_B9D6_596E_AFD5B0B54954 { get; set; }

        public string Pre_StreamFilters_72DB18D0_5751_AF79_1BD0_A62965C4FC29 { get; set; }

        public string Post_StreamFilters_72DB18D0_5751_AF79_1BD0_A62965C4FC29 { get; set; }

        public bool? Pre_PerformanceRateMonitorEnabled_115D3358_7A65_A92B_757F_B6B96B91B9F2 { get; set; }

        public bool? Post_PerformanceRateMonitorEnabled_115D3358_7A65_A92B_757F_B6B96B91B9F2 { get; set; }

        public Guid? Pre_MonitoringComputerGroup_B969C3F2_B76A_37DC_8387_3F9405A1DDEA { get; set; }

        public Guid? Post_MonitoringComputerGroup_B969C3F2_B76A_37DC_8387_3F9405A1DDEA { get; set; }

        public int? Pre_ExceptionRateMonitorInterval_767F6674_D46D_A888_A97F_493A55B1FFB9 { get; set; }

        public int? Post_ExceptionRateMonitorInterval_767F6674_D46D_A888_A97F_493A55B1FFB9 { get; set; }

        public int? Pre_SamplingRate_C291595C_6A59_7EE4_9A08_DD95423FBC06 { get; set; }

        public int? Post_SamplingRate_C291595C_6A59_7EE4_9A08_DD95423FBC06 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public string Pre_RequestFilters_9A1AE943_2761_7A0D_8490_7C21061F8CCC { get; set; }

        public string Post_RequestFilters_9A1AE943_2761_7A0D_8490_7C21061F8CCC { get; set; }

        public int? Pre_SensitivityThreshold_E59C8BBE_6B3D_4B30_1D1E_A639838C09FD { get; set; }

        public int? Post_SensitivityThreshold_E59C8BBE_6B3D_4B30_1D1E_A639838C09FD { get; set; }

        public int? Pre_AjaxThreshold_8B6FB64E_E955_B6AB_2F1A_41E86E3FF448 { get; set; }

        public int? Post_AjaxThreshold_8B6FB64E_E955_B6AB_2F1A_41E86E3FF448 { get; set; }

        public int? Pre_PageLoadThreshold_6027A5D2_E036_50A1_9823_C577D0491BEB { get; set; }

        public int? Post_PageLoadThreshold_6027A5D2_E036_50A1_9823_C577D0491BEB { get; set; }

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

        public bool? Pre_ExceptionAlerts_698BA713_5CDD_2F59_7024_6A9668F88CC1 { get; set; }

        public bool? Post_ExceptionAlerts_698BA713_5CDD_2F59_7024_6A9668F88CC1 { get; set; }

        public bool? Pre_PerformanceAlerts_878B16DA_3589_3D08_97F7_57C72AF87289 { get; set; }

        public bool? Post_PerformanceAlerts_878B16DA_3589_3D08_97F7_57C72AF87289 { get; set; }

        public bool? Pre_AvgRequestTimeMonitorEnabled_C99A8BD9_7111_36AB_2160_E1788BCC2B68 { get; set; }

        public bool? Post_AvgRequestTimeMonitorEnabled_C99A8BD9_7111_36AB_2160_E1788BCC2B68 { get; set; }

        [StringLength(256)]
        public string Pre_ApplicationName_6D56072B_DFE1_44F4_83AA_146329F5A52F { get; set; }

        [StringLength(256)]
        public string Post_ApplicationName_6D56072B_DFE1_44F4_83AA_146329F5A52F { get; set; }

        public string Pre_ResponseFilters_BA8C1861_53B9_9F1D_B40E_9954BADEA34C { get; set; }

        public string Post_ResponseFilters_BA8C1861_53B9_9F1D_B40E_9954BADEA34C { get; set; }

        public double? Pre_ExceptionRateMonitorThreshold_780A42E7_87BC_9B00_88A5_9FB4B1857693 { get; set; }

        public double? Post_ExceptionRateMonitorThreshold_780A42E7_87BC_9B00_88A5_9FB4B1857693 { get; set; }

        public int? Pre_DisabledContent_2BB11370_F1F5_9745_DA77_AD75BE479C95 { get; set; }

        public int? Post_DisabledContent_2BB11370_F1F5_9745_DA77_AD75BE479C95 { get; set; }

        public bool? Pre_ExceptionRateMonitorEnabled_7261DA36_3004_68E4_20CA_4EFE375DFF72 { get; set; }

        public bool? Post_ExceptionRateMonitorEnabled_7261DA36_3004_68E4_20CA_4EFE375DFF72 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
