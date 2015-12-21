namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$Windows$Server$2003$DiskPartition")]
    public partial class MTV_Microsoft_Windows_Server_2003_DiskPartition
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string BlockSize_5F2753D3_1BA5_D0A5_0937_B86316F9B28D { get; set; }

        [StringLength(256)]
        public string PrimaryPartition_503C0881_9221_BC4C_26C5_15B94FE8804A { get; set; }

        [StringLength(256)]
        public string Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [StringLength(256)]
        public string Bootable_64E7330B_3BD4_503C_75D3_87FFAE858FBA { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Type_DF3E08FA_33DE_C521_4F94_CEB60130835A { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Name_4C76A76A_1C63_4F95_77AD_13CCC16904C2 { get; set; }

        [StringLength(256)]
        public string Size_07E71C78_0D0C_E26E_9931_9E0AFA10F039 { get; set; }

        [StringLength(256)]
        public string DiskIndex_CF1EDAA5_BDBE_6CCE_4274_DC852AAE222E { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
