namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$WebApplicationTest$WebTest_Log")]
    public partial class MT_Microsoft_SystemCenter_WebApplicationTest_WebTest_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public int? Pre_IntervalInSeconds_EB64DB72_B1B4_734F_B5F6_02045FE5EDF2 { get; set; }

        public int? Post_IntervalInSeconds_EB64DB72_B1B4_734F_B5F6_02045FE5EDF2 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? Pre_ConsecutiveMatchCount_DF9DD26B_4312_E009_E5A3_D0F7CA8A80C3 { get; set; }

        public int? Post_ConsecutiveMatchCount_DF9DD26B_4312_E009_E5A3_D0F7CA8A80C3 { get; set; }

        public string Pre_Context_3245402F_4338_AB95_1093_408ED425BFBB { get; set; }

        public string Post_Context_3245402F_4338_AB95_1093_408ED425BFBB { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(36)]
        public string Pre_Location_0FA25EE2_552F_87B7_900A_040141003AEA { get; set; }

        [StringLength(36)]
        public string Post_Location_0FA25EE2_552F_87B7_900A_040141003AEA { get; set; }

        public bool? Pre_Alerting_DFA40526_FFC3_628A_F72D_E4F41F13988F { get; set; }

        public bool? Post_Alerting_DFA40526_FFC3_628A_F72D_E4F41F13988F { get; set; }

        public string Pre_TestConfig_7989CC38_5EE3_5C9A_42EF_710F26BC47E6 { get; set; }

        public string Post_TestConfig_7989CC38_5EE3_5C9A_42EF_710F26BC47E6 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        public string Pre_Parameters_406C7685_E2D2_2A2E_2CF7_84F84C04DA13 { get; set; }

        public string Post_Parameters_406C7685_E2D2_2A2E_2CF7_84F84C04DA13 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(36)]
        public string Pre_InstanceId_1C4ECB8E_D4C2_873C_F0E9_513879A13641 { get; set; }

        [StringLength(36)]
        public string Post_InstanceId_1C4ECB8E_D4C2_873C_F0E9_513879A13641 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
