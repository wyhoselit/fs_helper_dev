namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$Apm$WcfApplicationWcfTransaction")]
    public partial class MTV_Microsoft_SystemCenter_Apm_WcfApplicationWcfTransaction
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(512)]
        public string ClassName_6494B4D9_6FD8_75B7_E6F1_A4AC65DB7F5F { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? PerformanceThreshold_E41A4250_D253_BBC7_97E6_413DA39D1CAC { get; set; }

        [StringLength(512)]
        public string CounterInstance_6A9D4609_9BA4_6D0F_46D8_2885F5D0B593 { get; set; }

        public double? ExceptionRateMonitorThreshold_1D4B8E57_8A72_16F9_556E_A660F2C84F34 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(512)]
        public string MethodName_ABFEAF79_37B9_63A5_2211_C014B9D88FC8 { get; set; }

        public int? ExceptionRateMonitorInterval_46F97524_839B_E6ED_D2E5_ADE2C79AFCA4 { get; set; }

        public int? AvgRequestTimeMonitorThreshold_0122E3E9_2DD9_D6C5_4BC0_DBBA9754A812 { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string TransactionName_B74261D5_A2E0_957B_CE70_07B9D5DF3426 { get; set; }

        public int? PerformanceRateMonitorInterval_2DD5A9EF_A323_321A_6EE5_21AFF84A05A7 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public int? SensitivityThreshold_66E586A5_9DF6_2CA8_A4BA_8C1A9722FF5C { get; set; }

        public double? PerformanceRateMonitorThreshold_DB84278C_8F53_AB31_10EC_514F4D8968CA { get; set; }

        public int? AvgRequestTimeMonitorInterval_2F4143D5_B14D_7EAB_DB19_7DB638EEACC9 { get; set; }

        [StringLength(256)]
        public string ApplicationGroupId_29621CC9_FCF3_D08D_90C8_4998D7A49E2A { get; set; }

        [StringLength(512)]
        public string IISApplicationPath_406741AA_EFCC_C486_FE49_7382722F85A9 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
