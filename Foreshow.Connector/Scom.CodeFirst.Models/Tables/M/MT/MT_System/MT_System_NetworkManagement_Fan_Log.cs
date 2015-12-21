namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Fan_Log")]
    public partial class MT_System_NetworkManagement_Fan_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? Pre_AlarmIndex_20EFFFAC_5592_3824_F7A5_04FD58FE2EB8 { get; set; }

        public int? Post_AlarmIndex_20EFFFAC_5592_3824_F7A5_04FD58FE2EB8 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Index_020C23A0_E195_EB5D_81C6_396E8B7B98F7 { get; set; }

        [StringLength(256)]
        public string Post_Index_020C23A0_E195_EB5D_81C6_396E8B7B98F7 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_OwnerIndex_04C40793_8F43_E18D_5694_22A666F4F9FB { get; set; }

        [StringLength(256)]
        public string Post_OwnerIndex_04C40793_8F43_E18D_5694_22A666F4F9FB { get; set; }

        [StringLength(256)]
        public string Pre_Description_A782C9D3_F809_2DED_760B_B56A46256F09 { get; set; }

        [StringLength(256)]
        public string Post_Description_A782C9D3_F809_2DED_760B_B56A46256F09 { get; set; }

        [StringLength(256)]
        public string Pre_Key_78DD6973_976C_6E0B_CDCF_1CF9DA6A3AD1 { get; set; }

        [StringLength(256)]
        public string Post_Key_78DD6973_976C_6E0B_CDCF_1CF9DA6A3AD1 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
