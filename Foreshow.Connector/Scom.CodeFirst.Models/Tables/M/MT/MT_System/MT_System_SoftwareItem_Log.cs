namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$SoftwareItem_Log")]
    public partial class MT_System_SoftwareItem_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_ProductName_A5E0EFD1_6C10_CE40_F94E_092968332D03 { get; set; }

        [StringLength(256)]
        public string Post_ProductName_A5E0EFD1_6C10_CE40_F94E_092968332D03 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_MinorVersion_C79C42C0_7BCB_1E2A_0F8B_EF29A152371E { get; set; }

        [StringLength(256)]
        public string Post_MinorVersion_C79C42C0_7BCB_1E2A_0F8B_EF29A152371E { get; set; }

        [StringLength(256)]
        public string Pre_VersionString_AF0E8942_772E_7C25_5EFE_B21D6E2E41CE { get; set; }

        [StringLength(256)]
        public string Post_VersionString_AF0E8942_772E_7C25_5EFE_B21D6E2E41CE { get; set; }

        [StringLength(256)]
        public string Pre_MajorVersion_F9D67ADE_7F0F_2A04_AA87_BCE911A39413 { get; set; }

        [StringLength(256)]
        public string Post_MajorVersion_F9D67ADE_7F0F_2A04_AA87_BCE911A39413 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? Pre_LocaleID_23C78D0C_A837_AFF0_A421_A88AC5820429 { get; set; }

        public int? Post_LocaleID_23C78D0C_A837_AFF0_A421_A88AC5820429 { get; set; }

        public bool? Pre_IsVirtualApplication_D5F19CD1_22C4_8A47_593F_ADBD64D8026A { get; set; }

        public bool? Post_IsVirtualApplication_D5F19CD1_22C4_8A47_593F_ADBD64D8026A { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_Publisher_CC606490_641D_5F83_AC59_088C7E706264 { get; set; }

        [StringLength(256)]
        public string Post_Publisher_CC606490_641D_5F83_AC59_088C7E706264 { get; set; }

        [StringLength(256)]
        public string Pre_ProductCode_44CDDF1A_0A33_9F46_85D1_C9EC740C5E78 { get; set; }

        [StringLength(256)]
        public string Post_ProductCode_44CDDF1A_0A33_9F46_85D1_C9EC740C5E78 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
