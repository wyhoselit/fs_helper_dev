namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$Apm$CsmWebApplicationComponent")]
    public partial class MTV_Microsoft_SystemCenter_Apm_CsmWebApplicationComponent
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public double? PerformanceRateMonitorThreshold_42A63080_CD1C_390B_83E0_2FE4D5B56972 { get; set; }

        public string IPHeaders_D7CB13D4_999C_21AE_9250_4A92844F2D73 { get; set; }

        public int? PerformanceRateMonitorInterval_B23EB017_216A_B9D6_596E_AFD5B0B54954 { get; set; }

        public string StreamFilters_72DB18D0_5751_AF79_1BD0_A62965C4FC29 { get; set; }

        public bool? PerformanceRateMonitorEnabled_115D3358_7A65_A92B_757F_B6B96B91B9F2 { get; set; }

        public Guid? MonitoringComputerGroup_B969C3F2_B76A_37DC_8387_3F9405A1DDEA { get; set; }

        public int? ExceptionRateMonitorInterval_767F6674_D46D_A888_A97F_493A55B1FFB9 { get; set; }

        public int? SamplingRate_C291595C_6A59_7EE4_9A08_DD95423FBC06 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public string RequestFilters_9A1AE943_2761_7A0D_8490_7C21061F8CCC { get; set; }

        public int? SensitivityThreshold_E59C8BBE_6B3D_4B30_1D1E_A639838C09FD { get; set; }

        public int? AjaxThreshold_8B6FB64E_E955_B6AB_2F1A_41E86E3FF448 { get; set; }

        public int? PageLoadThreshold_6027A5D2_E036_50A1_9823_C577D0491BEB { get; set; }

        public int? AvgRequestTimeMonitorInterval_3D4F3F99_B488_DCD2_91C2_B3EB741D97DA { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public int? AvgRequestTimeMonitorThreshold_B489D9D1_D3A0_E35A_4B6A_1ADFC6499F86 { get; set; }

        public bool? ExceptionAlerts_698BA713_5CDD_2F59_7024_6A9668F88CC1 { get; set; }

        public bool? PerformanceAlerts_878B16DA_3589_3D08_97F7_57C72AF87289 { get; set; }

        public bool? AvgRequestTimeMonitorEnabled_C99A8BD9_7111_36AB_2160_E1788BCC2B68 { get; set; }

        [StringLength(256)]
        public string ApplicationName_6D56072B_DFE1_44F4_83AA_146329F5A52F { get; set; }

        public string ResponseFilters_BA8C1861_53B9_9F1D_B40E_9954BADEA34C { get; set; }

        public double? ExceptionRateMonitorThreshold_780A42E7_87BC_9B00_88A5_9FB4B1857693 { get; set; }

        public int? DisabledContent_2BB11370_F1F5_9745_DA77_AD75BE479C95 { get; set; }

        public bool? ExceptionRateMonitorEnabled_7261DA36_3004_68E4_20CA_4EFE375DFF72 { get; set; }

        [StringLength(512)]
        public string IISApplicationPath_7AA27C56_F75C_358E_DF4C_BA97C7C31C37 { get; set; }

        public Guid? Id_EE996801_C54E_6A13_0F3A_584738E7FB06 { get; set; }
    }
}
