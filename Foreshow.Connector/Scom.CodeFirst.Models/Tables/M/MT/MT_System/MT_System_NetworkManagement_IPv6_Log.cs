namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$IPv6_Log")]
    public partial class MT_System_NetworkManagement_IPv6_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Address_F7BF4190_95E0_AB1A_3983_68949A89C486 { get; set; }

        [StringLength(256)]
        public string Post_Address_F7BF4190_95E0_AB1A_3983_68949A89C486 { get; set; }

        [StringLength(256)]
        public string Pre_Description_6268DD26_79FE_55AC_37C4_747A109FA087 { get; set; }

        [StringLength(256)]
        public string Post_Description_6268DD26_79FE_55AC_37C4_747A109FA087 { get; set; }

        public int? Pre_PrefixLength_E5045876_9C6B_FDC1_698B_CC607622AE7B { get; set; }

        public int? Post_PrefixLength_E5045876_9C6B_FDC1_698B_CC607622AE7B { get; set; }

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
        public string Pre_Key_E5006F89_0A34_4C15_9347_822001C413F3 { get; set; }

        [StringLength(256)]
        public string Post_Key_E5006F89_0A34_4C15_9347_822001C413F3 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
