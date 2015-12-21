namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$HSRPEndpoint_Log")]
    public partial class MT_System_NetworkManagement_HSRPEndpoint_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(38)]
        public string Pre_InterfaceNumber_7C34F938_7620_A260_5CFA_6E2946E5547C { get; set; }

        [StringLength(38)]
        public string Post_InterfaceNumber_7C34F938_7620_A260_5CFA_6E2946E5547C { get; set; }

        [StringLength(256)]
        public string Pre_Description_6268DD26_79FE_55AC_37C4_747A109FA087 { get; set; }

        [StringLength(256)]
        public string Post_Description_6268DD26_79FE_55AC_37C4_747A109FA087 { get; set; }

        public int? Pre_Priority_0C0BCFBF_8269_3626_90E9_1591F5467501 { get; set; }

        public int? Post_Priority_0C0BCFBF_8269_3626_90E9_1591F5467501 { get; set; }

        [StringLength(256)]
        public string Pre_GroupNumber_77816C9B_7DA1_6AF5_F223_C1D5200CE1C4 { get; set; }

        [StringLength(256)]
        public string Post_GroupNumber_77816C9B_7DA1_6AF5_F223_C1D5200CE1C4 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_HSRPEndpointKey_A49CD248_0423_A8F4_4169_EB1D93DC2688 { get; set; }

        [StringLength(256)]
        public string Post_HSRPEndpointKey_A49CD248_0423_A8F4_4169_EB1D93DC2688 { get; set; }

        [StringLength(256)]
        public string Pre_Index_E79191D4_99C4_2EF7_60D1_5FA96BA5CB45 { get; set; }

        [StringLength(256)]
        public string Post_Index_E79191D4_99C4_2EF7_60D1_5FA96BA5CB45 { get; set; }

        [StringLength(256)]
        public string Pre_Key_E5006F89_0A34_4C15_9347_822001C413F3 { get; set; }

        [StringLength(256)]
        public string Post_Key_E5006F89_0A34_4C15_9347_822001C413F3 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
