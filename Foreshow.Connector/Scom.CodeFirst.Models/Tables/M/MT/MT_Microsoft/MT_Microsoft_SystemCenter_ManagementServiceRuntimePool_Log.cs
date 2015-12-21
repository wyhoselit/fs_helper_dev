namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$ManagementServiceRuntimePool_Log")]
    public partial class MT_Microsoft_SystemCenter_ManagementServiceRuntimePool_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? Pre_UseDefaultObserver_4D15741A_DCDD_D148_8571_1CA720ECEF01 { get; set; }

        public bool? Post_UseDefaultObserver_4D15741A_DCDD_D148_8571_1CA720ECEF01 { get; set; }

        [StringLength(4000)]
        public string Pre_Description_7E313F72_40AA_9270_024A_88281E562876 { get; set; }

        [StringLength(4000)]
        public string Post_Description_7E313F72_40AA_9270_024A_88281E562876 { get; set; }

        [StringLength(256)]
        public string Pre_Name_761097C7_8EA8_EAD8_5039_C5A81D0A5473 { get; set; }

        [StringLength(256)]
        public string Post_Name_761097C7_8EA8_EAD8_5039_C5A81D0A5473 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? Pre_MembershipVersion_55C11DF7_009F_8DA0_E040_AE978788F0A1 { get; set; }

        public int? Post_MembershipVersion_55C11DF7_009F_8DA0_E040_AE978788F0A1 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public bool? Pre_IsDynamic_BBAE5CB6_FCE0_8CA7_507C_B698E88F4CB8 { get; set; }

        public bool? Post_IsDynamic_BBAE5CB6_FCE0_8CA7_507C_B698E88F4CB8 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
