namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$ApplicationMonitoring$Net$ApplicationComponentGroup")]
    public partial class MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_ApplicationComponentGroup
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public bool? ConnectivityAlerts_DA1BB9FD_5B49_FE2E_628F_A2C4DB39A96A { get; set; }

        public bool? PerformanceAlerts_84183480_92AF_AB96_7E2F_3AE9EBCE5380 { get; set; }

        public bool? CsmPerformanceAlerts_15143CFC_6B34_B879_F206_25440CA925DC { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public string ExceptionTrackings_4D080BEB_E87D_575B_194F_27D29F0AB2C8 { get; set; }

        public int? SensitivityThreshold_B0999BF3_F61A_C951_210E_A4E593D9EC32 { get; set; }

        public int? SamplingRate_B589B086_8D98_B3E2_C54A_75F329858C27 { get; set; }

        public bool? CsmExceptionAlerts_6E8AEA7E_1A7B_F266_439A_B18A58EEBF64 { get; set; }

        public double? PerformanceRateMonitorThreshold_43BFF710_3640_4A55_6D24_C06A537861F0 { get; set; }

        public string EncryptionKey_7C57D688_9219_B415_D63B_D42A625145A9 { get; set; }

        public Guid? MonitoringComputerGroup_07B4FF71_9321_A676_07F6_DA35505AC133 { get; set; }

        public Guid? CsmMonitoringComputerGroup_1B7A3A94_27B0_4B69_C516_676D4C8C6B23 { get; set; }

        public double? CsmPerformanceRateMonitorThreshold_B6F631C6_A784_7F0F_9874_52B7AE5AC79F { get; set; }

        public bool? CollectAllExceptions_9CECB959_7F3A_ACE8_6DEA_8C0036A888D0 { get; set; }

        public int? DisabledContent_0D85D577_1357_B286_9029_437E11D8131B { get; set; }

        [StringLength(256)]
        public string ApplicationName_5FBFF83D_5621_0F8E_648D_A7CEB6E6D441 { get; set; }

        public bool? SecurityAlerts_A052080E_F1F1_3B3E_BC4D_9F2853912D3B { get; set; }

        public bool? CsmExceptionRateMonitorEnabled_AD9B63CC_249E_92BA_8004_3B56DCC27083 { get; set; }

        public int? AvgRequestTimeMonitorInterval_401853D0_D544_B0FF_9634_4011D1634C8D { get; set; }

        public int? CsmAvgRequestTimeMonitorThreshold_0EC04C86_9FB9_8265_C651_1F9C4C86C550 { get; set; }

        public int? AvgRequestTimeMonitorThreshold_BA083ED6_2150_8B4B_AB7A_CFCFE0425B86 { get; set; }

        public double? CsmExceptionRateMonitorThreshold_F6679609_A7BA_BE6D_F6C6_4EB804CB37D3 { get; set; }

        public bool? CsmAvgRequestTimeMonitorEnabled_B81D3E1E_CE6E_0E29_9A90_586AE396D28F { get; set; }

        public int? CsmExceptionRateMonitorInterval_DD255B1A_4BE6_C072_5BEA_94F8AE775C7C { get; set; }

        [StringLength(256)]
        public string AllSettingsHash_CF637656_6975_63D9_E883_BADBBED6EC20 { get; set; }

        public string Namespaces_66F4C322_1506_21F1_70C8_6D3BF954E449 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? CsmAvgRequestTimeMonitorInterval_D7036CA5_799C_D2C6_9E18_AF91B7E1EDFF { get; set; }

        public Guid Id_EE996801_C54E_6A13_0F3A_584738E7FB06 { get; set; }

        public string ExceptionHandlers_A04B69A5_C6DC_8F38_B319_5AE650A7DEF8 { get; set; }

        public int? CsmPerformanceRateMonitorInterval_F20DCC95_5F42_7A7B_60CB_6FB8AE4B0AEC { get; set; }

        public int? ExceptionRateMonitorInterval_CABB6610_AF20_8A53_B862_BF7BBECF6CA9 { get; set; }

        public bool? AppFailureAlerts_73E894D1_DD0C_6AD0_B086_12BFD46E6629 { get; set; }

        public int? CsmAjaxThreshold_F8702120_642C_2EA0_F71D_CFCBDC22155A { get; set; }

        public int? PerformanceRateMonitorInterval_D25AB398_CFCB_8513_5D08_B3DD472E0DFE { get; set; }

        public int? PerformanceThreshold_53B82EC4_BA10_E613_205A_57900F60FAB9 { get; set; }

        public double? ExceptionRateMonitorThreshold_390A2177_F2E4_7619_0735_9F921804AA4E { get; set; }

        public int? CsmSensitivityThreshold_C054C736_99E4_044C_A2FA_8C1CCC50BDDF { get; set; }

        public string StreamFilters_1EB5E118_1CE3_0CFF_5231_5935BD7F6E2B { get; set; }

        public string Resources_59756146_6D99_0A27_9A05_997AC77738AC { get; set; }

        public bool? CsmPerformanceRateMonitorEnabled_0E10C75A_BE6E_9FBB_6758_EA509E48C700 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public string IPHeaders_94C37ECD_4412_7DFB_32EE_1D1EDDDEA8D8 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public bool? PerformanceRateMonitorEnabled_006AC9F4_2C8A_0778_1F57_73B75F8F39F4 { get; set; }

        public int? CsmPageLoadThreshold_22E217D7_E54A_1CE6_D498_FB259174F5A7 { get; set; }

        public string ResponseFilters_A7238D54_CC82_F906_54CF_07DD4364F4B6 { get; set; }

        public string RequestFilters_07E253DB_4202_0FCE_9FFE_E9A89955CCAE { get; set; }

        public bool? AvgRequestTimeMonitorEnabled_922322A1_C7A6_78BD_2382_E4837EDDEBB7 { get; set; }

        public bool? ExceptionRateMonitorEnabled_BDA4ABB3_E11F_3DC0_CBE0_3951F43D5BA4 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
