namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Apm$NTServiceFunctionTransaction_Log")]
    public partial class MT_Microsoft_SystemCenter_Apm_NTServiceFunctionTransaction_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? Pre_PerformanceThreshold_E41A4250_D253_BBC7_97E6_413DA39D1CAC { get; set; }

        public int? Post_PerformanceThreshold_E41A4250_D253_BBC7_97E6_413DA39D1CAC { get; set; }

        [StringLength(512)]
        public string Pre_CounterInstance_6A9D4609_9BA4_6D0F_46D8_2885F5D0B593 { get; set; }

        [StringLength(512)]
        public string Post_CounterInstance_6A9D4609_9BA4_6D0F_46D8_2885F5D0B593 { get; set; }

        public double? Pre_ExceptionRateMonitorThreshold_1D4B8E57_8A72_16F9_556E_A660F2C84F34 { get; set; }

        public double? Post_ExceptionRateMonitorThreshold_1D4B8E57_8A72_16F9_556E_A660F2C84F34 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(512)]
        public string Pre_FunctionModule_93F1B2E2_064D_03DD_9D30_A8F830AA774A { get; set; }

        [StringLength(512)]
        public string Post_FunctionModule_93F1B2E2_064D_03DD_9D30_A8F830AA774A { get; set; }

        public int? Pre_ExceptionRateMonitorInterval_46F97524_839B_E6ED_D2E5_ADE2C79AFCA4 { get; set; }

        public int? Post_ExceptionRateMonitorInterval_46F97524_839B_E6ED_D2E5_ADE2C79AFCA4 { get; set; }

        public int? Pre_AvgRequestTimeMonitorThreshold_0122E3E9_2DD9_D6C5_4BC0_DBBA9754A812 { get; set; }

        public int? Post_AvgRequestTimeMonitorThreshold_0122E3E9_2DD9_D6C5_4BC0_DBBA9754A812 { get; set; }

        [StringLength(256)]
        public string Pre_TransactionName_B74261D5_A2E0_957B_CE70_07B9D5DF3426 { get; set; }

        [StringLength(256)]
        public string Post_TransactionName_B74261D5_A2E0_957B_CE70_07B9D5DF3426 { get; set; }

        public int? Pre_PerformanceRateMonitorInterval_2DD5A9EF_A323_321A_6EE5_21AFF84A05A7 { get; set; }

        public int? Post_PerformanceRateMonitorInterval_2DD5A9EF_A323_321A_6EE5_21AFF84A05A7 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public int? Pre_SensitivityThreshold_66E586A5_9DF6_2CA8_A4BA_8C1A9722FF5C { get; set; }

        public int? Post_SensitivityThreshold_66E586A5_9DF6_2CA8_A4BA_8C1A9722FF5C { get; set; }

        [StringLength(512)]
        public string Pre_FunctionName_A27E10CC_342F_56CB_98A3_1EAD351B43E4 { get; set; }

        [StringLength(512)]
        public string Post_FunctionName_A27E10CC_342F_56CB_98A3_1EAD351B43E4 { get; set; }

        public double? Pre_PerformanceRateMonitorThreshold_DB84278C_8F53_AB31_10EC_514F4D8968CA { get; set; }

        public double? Post_PerformanceRateMonitorThreshold_DB84278C_8F53_AB31_10EC_514F4D8968CA { get; set; }

        public int? Pre_AvgRequestTimeMonitorInterval_2F4143D5_B14D_7EAB_DB19_7DB638EEACC9 { get; set; }

        public int? Post_AvgRequestTimeMonitorInterval_2F4143D5_B14D_7EAB_DB19_7DB638EEACC9 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
