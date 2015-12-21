namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Server$2008$DiskPartition_Log")]
    public partial class MT_Microsoft_Windows_Server_2008_DiskPartition_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_BlockSize_5F2753D3_1BA5_D0A5_0937_B86316F9B28D { get; set; }

        [StringLength(256)]
        public string Post_BlockSize_5F2753D3_1BA5_D0A5_0937_B86316F9B28D { get; set; }

        [StringLength(256)]
        public string Pre_PrimaryPartition_503C0881_9221_BC4C_26C5_15B94FE8804A { get; set; }

        [StringLength(256)]
        public string Post_PrimaryPartition_503C0881_9221_BC4C_26C5_15B94FE8804A { get; set; }

        [StringLength(256)]
        public string Pre_Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [StringLength(256)]
        public string Post_Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [StringLength(256)]
        public string Pre_Bootable_64E7330B_3BD4_503C_75D3_87FFAE858FBA { get; set; }

        [StringLength(256)]
        public string Post_Bootable_64E7330B_3BD4_503C_75D3_87FFAE858FBA { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Type_DF3E08FA_33DE_C521_4F94_CEB60130835A { get; set; }

        [StringLength(256)]
        public string Post_Type_DF3E08FA_33DE_C521_4F94_CEB60130835A { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_Name_4C76A76A_1C63_4F95_77AD_13CCC16904C2 { get; set; }

        [StringLength(256)]
        public string Post_Name_4C76A76A_1C63_4F95_77AD_13CCC16904C2 { get; set; }

        [StringLength(256)]
        public string Pre_Size_07E71C78_0D0C_E26E_9931_9E0AFA10F039 { get; set; }

        [StringLength(256)]
        public string Post_Size_07E71C78_0D0C_E26E_9931_9E0AFA10F039 { get; set; }

        [StringLength(256)]
        public string Pre_DiskIndex_CF1EDAA5_BDBE_6CCE_4274_DC852AAE222E { get; set; }

        [StringLength(256)]
        public string Post_DiskIndex_CF1EDAA5_BDBE_6CCE_4274_DC852AAE222E { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
