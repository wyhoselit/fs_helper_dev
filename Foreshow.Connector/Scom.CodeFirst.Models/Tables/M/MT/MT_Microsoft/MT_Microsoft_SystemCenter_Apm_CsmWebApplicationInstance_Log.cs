namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Apm$CsmWebApplicationInstance_Log")]
    public partial class MT_Microsoft_SystemCenter_Apm_CsmWebApplicationInstance_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? Pre_AvgRequestTimeMonitorInterval_6BA69166_4B08_6A8B_7687_654501026AA9 { get; set; }

        public int? Post_AvgRequestTimeMonitorInterval_6BA69166_4B08_6A8B_7687_654501026AA9 { get; set; }

        [StringLength(256)]
        public string Pre_ApplicationGroupName_68912EB1_0C6A_DAD8_852D_9754E313CE2C { get; set; }

        [StringLength(256)]
        public string Post_ApplicationGroupName_68912EB1_0C6A_DAD8_852D_9754E313CE2C { get; set; }

        public bool? Pre_ExceptionAlerts_FB1A01CA_6AEC_C93C_6DC4_4BE24AA2D01B { get; set; }

        public bool? Post_ExceptionAlerts_FB1A01CA_6AEC_C93C_6DC4_4BE24AA2D01B { get; set; }

        public int? Pre_SensitivityThreshold_1AA7344D_A619_6BA5_C14E_592090AF1A31 { get; set; }

        public int? Post_SensitivityThreshold_1AA7344D_A619_6BA5_C14E_592090AF1A31 { get; set; }

        public string Pre_ResponseFilters_0E41A2A3_9627_2EF8_EC66_B2AED463BEE9 { get; set; }

        public string Post_ResponseFilters_0E41A2A3_9627_2EF8_EC66_B2AED463BEE9 { get; set; }

        [StringLength(512)]
        public string Pre_CounterInstance_E44F2093_F5A6_E776_513E_7121022DFCFD { get; set; }

        [StringLength(512)]
        public string Post_CounterInstance_E44F2093_F5A6_E776_513E_7121022DFCFD { get; set; }

        public double? Pre_PerformanceRateMonitorThreshold_445E98E0_3CDB_5C87_69D5_2B32B71498DA { get; set; }

        public double? Post_PerformanceRateMonitorThreshold_445E98E0_3CDB_5C87_69D5_2B32B71498DA { get; set; }

        public string Pre_RequestFilters_DF9AEDA6_F0B3_575A_8491_65944CD73E8B { get; set; }

        public string Post_RequestFilters_DF9AEDA6_F0B3_575A_8491_65944CD73E8B { get; set; }

        public int? Pre_AjaxThreshold_93F26715_F711_AF0C_8C31_CE6B5538ABCD { get; set; }

        public int? Post_AjaxThreshold_93F26715_F711_AF0C_8C31_CE6B5538ABCD { get; set; }

        public int? Pre_DisabledContent_627E9F37_BB0E_FB27_6711_74A265F9266B { get; set; }

        public int? Post_DisabledContent_627E9F37_BB0E_FB27_6711_74A265F9266B { get; set; }

        public bool? Pre_PerformanceAlerts_15A1A50B_7E3D_2FD8_7654_17CBB73C9659 { get; set; }

        public bool? Post_PerformanceAlerts_15A1A50B_7E3D_2FD8_7654_17CBB73C9659 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(512)]
        public string Pre_IISApplicationPath_733223B8_D8C1_E9B1_9BBC_3DCAF7166CEF { get; set; }

        [StringLength(512)]
        public string Post_IISApplicationPath_733223B8_D8C1_E9B1_9BBC_3DCAF7166CEF { get; set; }

        public double? Pre_ExceptionRateMonitorThreshold_233822F4_A33A_302E_D424_F5AD97A2E8FA { get; set; }

        public double? Post_ExceptionRateMonitorThreshold_233822F4_A33A_302E_D424_F5AD97A2E8FA { get; set; }

        [StringLength(256)]
        public string Pre_ApplicationGroupId_29621CC9_FCF3_D08D_90C8_4998D7A49E2A { get; set; }

        [StringLength(256)]
        public string Post_ApplicationGroupId_29621CC9_FCF3_D08D_90C8_4998D7A49E2A { get; set; }

        public int? Pre_PageLoadThreshold_2BEFCAA3_CE9C_5249_0E7C_08A8257FD51A { get; set; }

        public int? Post_PageLoadThreshold_2BEFCAA3_CE9C_5249_0E7C_08A8257FD51A { get; set; }

        public int? Pre_ExceptionRateMonitorInterval_7549E7B5_686E_3855_46EF_9307F513E947 { get; set; }

        public int? Post_ExceptionRateMonitorInterval_7549E7B5_686E_3855_46EF_9307F513E947 { get; set; }

        public int? Pre_SamplingRate_A9AE5036_210D_18E9_CE46_35409A86A1B7 { get; set; }

        public int? Post_SamplingRate_A9AE5036_210D_18E9_CE46_35409A86A1B7 { get; set; }

        [StringLength(256)]
        public string Pre_ApplicationName_CDEF0338_455F_866E_5B27_AAB852C1215F { get; set; }

        [StringLength(256)]
        public string Post_ApplicationName_CDEF0338_455F_866E_5B27_AAB852C1215F { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        public int? Pre_PerformanceRateMonitorInterval_AA780732_E791_4880_7031_70BEAF0F64F2 { get; set; }

        public int? Post_PerformanceRateMonitorInterval_AA780732_E791_4880_7031_70BEAF0F64F2 { get; set; }

        public string Pre_IPHeaders_4F0D91CD_A3C6_AD34_F46E_8937F70F4DC1 { get; set; }

        public string Post_IPHeaders_4F0D91CD_A3C6_AD34_F46E_8937F70F4DC1 { get; set; }

        public string Pre_EncryptionKey_77988267_C2BF_750A_7BF4_2CBEC50344BA { get; set; }

        public string Post_EncryptionKey_77988267_C2BF_750A_7BF4_2CBEC50344BA { get; set; }

        public int? Pre_AvgRequestTimeMonitorThreshold_92C627E4_DC5E_650C_6234_467AA0BE2CE5 { get; set; }

        public int? Post_AvgRequestTimeMonitorThreshold_92C627E4_DC5E_650C_6234_467AA0BE2CE5 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public string Pre_StreamFilters_89C46EFA_7B08_0509_FCAC_3F5470301813 { get; set; }

        public string Post_StreamFilters_89C46EFA_7B08_0509_FCAC_3F5470301813 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
