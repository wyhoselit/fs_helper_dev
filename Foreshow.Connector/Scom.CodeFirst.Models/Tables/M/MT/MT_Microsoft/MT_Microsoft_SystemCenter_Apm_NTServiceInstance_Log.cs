namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Apm$NTServiceInstance_Log")]
    public partial class MT_Microsoft_SystemCenter_Apm_NTServiceInstance_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public string Pre_ExceptionHandlers_BA16712A_9998_D0EE_FE55_7A4C140A624C { get; set; }

        public string Post_ExceptionHandlers_BA16712A_9998_D0EE_FE55_7A4C140A624C { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? Pre_AvgRequestTimeMonitorInterval_6BA69166_4B08_6A8B_7687_654501026AA9 { get; set; }

        public int? Post_AvgRequestTimeMonitorInterval_6BA69166_4B08_6A8B_7687_654501026AA9 { get; set; }

        [StringLength(256)]
        public string Pre_ApplicationGroupName_68912EB1_0C6A_DAD8_852D_9754E313CE2C { get; set; }

        [StringLength(256)]
        public string Post_ApplicationGroupName_68912EB1_0C6A_DAD8_852D_9754E313CE2C { get; set; }

        public string Pre_ServiceProcessName_A5CFAEDC_D632_C0D7_6E7A_A1ECE3C56F1E { get; set; }

        public string Post_ServiceProcessName_A5CFAEDC_D632_C0D7_6E7A_A1ECE3C56F1E { get; set; }

        [StringLength(512)]
        public string Pre_CounterInstance_F93DE775_953F_648C_8951_7F53AE7C142C { get; set; }

        [StringLength(512)]
        public string Post_CounterInstance_F93DE775_953F_648C_8951_7F53AE7C142C { get; set; }

        public int? Pre_SensitivityThreshold_83C92DE1_164B_7742_87BA_3336CB57937A { get; set; }

        public int? Post_SensitivityThreshold_83C92DE1_164B_7742_87BA_3336CB57937A { get; set; }

        public double? Pre_PerformanceRateMonitorThreshold_445E98E0_3CDB_5C87_69D5_2B32B71498DA { get; set; }

        public double? Post_PerformanceRateMonitorThreshold_445E98E0_3CDB_5C87_69D5_2B32B71498DA { get; set; }

        public string Pre_Namespaces_E9A0F111_6B14_F2DC_960B_9B6B4E41F6C9 { get; set; }

        public string Post_Namespaces_E9A0F111_6B14_F2DC_960B_9B6B4E41F6C9 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceName_E6BAAB57_63CA_BE03_E3F7_9D0BDF9F4A28 { get; set; }

        [StringLength(256)]
        public string Post_ServiceName_E6BAAB57_63CA_BE03_E3F7_9D0BDF9F4A28 { get; set; }

        public string Pre_ExceptionTrackings_663D255A_C475_DFFE_4E71_BC277BC1376B { get; set; }

        public string Post_ExceptionTrackings_663D255A_C475_DFFE_4E71_BC277BC1376B { get; set; }

        public bool? Pre_CollectAllExceptions_FE55A398_A9E2_016B_43AB_85944B669495 { get; set; }

        public bool? Post_CollectAllExceptions_FE55A398_A9E2_016B_43AB_85944B669495 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public double? Pre_ExceptionRateMonitorThreshold_233822F4_A33A_302E_D424_F5AD97A2E8FA { get; set; }

        public double? Post_ExceptionRateMonitorThreshold_233822F4_A33A_302E_D424_F5AD97A2E8FA { get; set; }

        [StringLength(256)]
        public string Pre_ApplicationGroupId_29621CC9_FCF3_D08D_90C8_4998D7A49E2A { get; set; }

        [StringLength(256)]
        public string Post_ApplicationGroupId_29621CC9_FCF3_D08D_90C8_4998D7A49E2A { get; set; }

        public string Pre_Resources_3B100249_8EEC_E452_DCC9_17624314954F { get; set; }

        public string Post_Resources_3B100249_8EEC_E452_DCC9_17624314954F { get; set; }

        public int? Pre_PerformanceThreshold_A150A06F_3A68_25EB_E133_9ADE70F2F6AD { get; set; }

        public int? Post_PerformanceThreshold_A150A06F_3A68_25EB_E133_9ADE70F2F6AD { get; set; }

        public int? Pre_ExceptionRateMonitorInterval_7549E7B5_686E_3855_46EF_9307F513E947 { get; set; }

        public int? Post_ExceptionRateMonitorInterval_7549E7B5_686E_3855_46EF_9307F513E947 { get; set; }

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

        public int? Pre_AvgRequestTimeMonitorThreshold_92C627E4_DC5E_650C_6234_467AA0BE2CE5 { get; set; }

        public int? Post_AvgRequestTimeMonitorThreshold_92C627E4_DC5E_650C_6234_467AA0BE2CE5 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
