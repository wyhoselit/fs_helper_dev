namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$Apm$ApmAgent")]
    public partial class MTV_Microsoft_SystemCenter_Apm_ApmAgent
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? PerformanceThreshold_FE0AD259_F3C3_6E3E_9C9B_58711ADAA50A { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? SensitivityThreshold_252C8CA2_DD72_1E40_EB2D_525933BD63EB { get; set; }

        public bool? EnableDisableEventThrottling_91390CBD_CDD3_3085_3215_99ADBCC5B2BE { get; set; }

        public bool? EnableAllCriticalExceptions_08BBE584_0296_A9ED_CE3C_9050EF7D91FE { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public bool? EnableMonitoringAllWebApplications_DA393112_A84E_D44D_E246_AA7D3B74BEA2 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
