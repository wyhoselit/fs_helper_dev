namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$VLAN")]
    public partial class MT_System_NetworkManagement_VLAN
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string VLANKey_30B8D061_67A6_73B7_C093_38D45A574046 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Required]
        [StringLength(256)]
        public string Key_964DA60D_F9AE_32BC_AC16_AA8E0C182B95 { get; set; }

        [StringLength(256)]
        public string MembershipCriteria_6A5DC42D_FDAA_B0AB_38D0_4A7D27E53A73 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Description_026A7983_1951_571A_FAEF_C722B828C560 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public int? VLANNumber_D9F996B6_1880_6615_63A8_972F45D63A08 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
