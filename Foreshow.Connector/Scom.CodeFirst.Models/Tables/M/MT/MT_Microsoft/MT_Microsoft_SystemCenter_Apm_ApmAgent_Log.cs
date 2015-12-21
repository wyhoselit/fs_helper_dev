namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Apm$ApmAgent_Log")]
    public partial class MT_Microsoft_SystemCenter_Apm_ApmAgent_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? Pre_PerformanceThreshold_FE0AD259_F3C3_6E3E_9C9B_58711ADAA50A { get; set; }

        public int? Post_PerformanceThreshold_FE0AD259_F3C3_6E3E_9C9B_58711ADAA50A { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? Pre_SensitivityThreshold_252C8CA2_DD72_1E40_EB2D_525933BD63EB { get; set; }

        public int? Post_SensitivityThreshold_252C8CA2_DD72_1E40_EB2D_525933BD63EB { get; set; }

        public bool? Pre_EnableDisableEventThrottling_91390CBD_CDD3_3085_3215_99ADBCC5B2BE { get; set; }

        public bool? Post_EnableDisableEventThrottling_91390CBD_CDD3_3085_3215_99ADBCC5B2BE { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        public bool? Pre_EnableAllCriticalExceptions_08BBE584_0296_A9ED_CE3C_9050EF7D91FE { get; set; }

        public bool? Post_EnableAllCriticalExceptions_08BBE584_0296_A9ED_CE3C_9050EF7D91FE { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public bool? Pre_EnableMonitoringAllWebApplications_DA393112_A84E_D44D_E246_AA7D3B74BEA2 { get; set; }

        public bool? Post_EnableMonitoringAllWebApplications_DA393112_A84E_D44D_E246_AA7D3B74BEA2 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
