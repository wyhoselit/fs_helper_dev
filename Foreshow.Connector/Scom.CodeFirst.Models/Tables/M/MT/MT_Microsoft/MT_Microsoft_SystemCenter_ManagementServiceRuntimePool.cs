namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$ManagementServiceRuntimePool")]
    public partial class MT_Microsoft_SystemCenter_ManagementServiceRuntimePool
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? UseDefaultObserver_4D15741A_DCDD_D148_8571_1CA720ECEF01 { get; set; }

        [StringLength(4000)]
        public string Description_7E313F72_40AA_9270_024A_88281E562876 { get; set; }

        [Required]
        [StringLength(256)]
        public string Name_761097C7_8EA8_EAD8_5039_C5A81D0A5473 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? MembershipVersion_55C11DF7_009F_8DA0_E040_AE978788F0A1 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public bool? IsDynamic_BBAE5CB6_FCE0_8CA7_507C_B698E88F4CB8 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
