namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$Apm$CsmWebApplicationInstance")]
    public partial class MTV_Microsoft_SystemCenter_Apm_CsmWebApplicationInstance
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? AvgRequestTimeMonitorInterval_6BA69166_4B08_6A8B_7687_654501026AA9 { get; set; }

        [StringLength(256)]
        public string ApplicationGroupName_68912EB1_0C6A_DAD8_852D_9754E313CE2C { get; set; }

        public bool? ExceptionAlerts_FB1A01CA_6AEC_C93C_6DC4_4BE24AA2D01B { get; set; }

        public int? SensitivityThreshold_1AA7344D_A619_6BA5_C14E_592090AF1A31 { get; set; }

        public string ResponseFilters_0E41A2A3_9627_2EF8_EC66_B2AED463BEE9 { get; set; }

        [StringLength(512)]
        public string CounterInstance_E44F2093_F5A6_E776_513E_7121022DFCFD { get; set; }

        public double? PerformanceRateMonitorThreshold_445E98E0_3CDB_5C87_69D5_2B32B71498DA { get; set; }

        public string RequestFilters_DF9AEDA6_F0B3_575A_8491_65944CD73E8B { get; set; }

        public int? AjaxThreshold_93F26715_F711_AF0C_8C31_CE6B5538ABCD { get; set; }

        public int? DisabledContent_627E9F37_BB0E_FB27_6711_74A265F9266B { get; set; }

        public bool? PerformanceAlerts_15A1A50B_7E3D_2FD8_7654_17CBB73C9659 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(512)]
        public string IISApplicationPath_733223B8_D8C1_E9B1_9BBC_3DCAF7166CEF { get; set; }

        public double? ExceptionRateMonitorThreshold_233822F4_A33A_302E_D424_F5AD97A2E8FA { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string ApplicationGroupId_29621CC9_FCF3_D08D_90C8_4998D7A49E2A { get; set; }

        public int? PageLoadThreshold_2BEFCAA3_CE9C_5249_0E7C_08A8257FD51A { get; set; }

        public int? ExceptionRateMonitorInterval_7549E7B5_686E_3855_46EF_9307F513E947 { get; set; }

        public int? SamplingRate_A9AE5036_210D_18E9_CE46_35409A86A1B7 { get; set; }

        [StringLength(256)]
        public string ApplicationName_CDEF0338_455F_866E_5B27_AAB852C1215F { get; set; }

        public int? PerformanceRateMonitorInterval_AA780732_E791_4880_7031_70BEAF0F64F2 { get; set; }

        public string IPHeaders_4F0D91CD_A3C6_AD34_F46E_8937F70F4DC1 { get; set; }

        public string EncryptionKey_77988267_C2BF_750A_7BF4_2CBEC50344BA { get; set; }

        public int? AvgRequestTimeMonitorThreshold_92C627E4_DC5E_650C_6234_467AA0BE2CE5 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public string StreamFilters_89C46EFA_7B08_0509_FCAC_3F5470301813 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
