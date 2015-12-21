namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$NetworkManagement$IPv6")]
    public partial class MTV_System_NetworkManagement_IPv6
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string Address_F7BF4190_95E0_AB1A_3983_68949A89C486 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Description_6268DD26_79FE_55AC_37C4_747A109FA087 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Key_E5006F89_0A34_4C15_9347_822001C413F3 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? PrefixLength_E5045876_9C6B_FDC1_698B_CC607622AE7B { get; set; }

        [StringLength(256)]
        public string Index_504A190E_0617_1277_B1EC_59BBA84E6855 { get; set; }

        [StringLength(256)]
        public string DuplicatedBySystems_D55BDA86_BE3B_408E_567A_D30A0E33CC32 { get; set; }
    }
}
