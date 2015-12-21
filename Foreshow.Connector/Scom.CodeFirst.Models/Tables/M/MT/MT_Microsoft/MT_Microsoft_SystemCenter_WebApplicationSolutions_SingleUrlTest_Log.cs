namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$WebApplicationSolutions$SingleUrlTest_Log")]
    public partial class MT_Microsoft_SystemCenter_WebApplicationSolutions_SingleUrlTest_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? Pre_AlertingOnTest_9C947C34_2942_22AB_663B_00CCD919F5BE { get; set; }

        public bool? Post_AlertingOnTest_9C947C34_2942_22AB_663B_00CCD919F5BE { get; set; }

        public string Pre_TestConfig_71A56C18_0B6B_5F63_B211_21332369555A { get; set; }

        public string Post_TestConfig_71A56C18_0B6B_5F63_B211_21332369555A { get; set; }

        public string Pre_Context_4A438E0D_41CE_1FDE_0D5B_63E5669F8DC7 { get; set; }

        public string Post_Context_4A438E0D_41CE_1FDE_0D5B_63E5669F8DC7 { get; set; }

        [StringLength(36)]
        public string Pre_InstanceId_6F1A81E5_0BD5_CE02_4A8F_7FB314F28308 { get; set; }

        [StringLength(36)]
        public string Post_InstanceId_6F1A81E5_0BD5_CE02_4A8F_7FB314F28308 { get; set; }

        public int? Pre_IntervalInSeconds_3AEED1F5_0059_B82D_D64C_BD18C931C716 { get; set; }

        public int? Post_IntervalInSeconds_3AEED1F5_0059_B82D_D64C_BD18C931C716 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public string Pre_Locations_8828BD35_D33F_1D66_257F_E52488E0EC81 { get; set; }

        public string Post_Locations_8828BD35_D33F_1D66_257F_E52488E0EC81 { get; set; }

        public string Pre_Parameters_2DF13F52_3A6B_BEE5_6BF2_341337887BC8 { get; set; }

        public string Post_Parameters_2DF13F52_3A6B_BEE5_6BF2_341337887BC8 { get; set; }

        public bool? Pre_Alerting_4337501D_D1AC_0C3B_2FBE_745B9608D4A9 { get; set; }

        public bool? Post_Alerting_4337501D_D1AC_0C3B_2FBE_745B9608D4A9 { get; set; }

        public int? Pre_ConsecutiveMatchCount_B64E3209_442C_4811_C4CB_7B9B78D8AA1A { get; set; }

        public int? Post_ConsecutiveMatchCount_B64E3209_442C_4811_C4CB_7B9B78D8AA1A { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
