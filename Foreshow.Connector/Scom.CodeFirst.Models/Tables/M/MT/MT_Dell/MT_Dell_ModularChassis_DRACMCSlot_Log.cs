namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$ModularChassis$DRACMCSlot_Log")]
    public partial class MT_Dell_ModularChassis_DRACMCSlot_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_ServiceTag_9EAE3860_BE1B_6FA5_3C93_959A7F0F80F8 { get; set; }

        [StringLength(256)]
        public string Post_ServiceTag_9EAE3860_BE1B_6FA5_3C93_959A7F0F80F8 { get; set; }

        [StringLength(256)]
        public string Pre_OccupiedSlot_8BC9B573_E5F9_6A40_BED6_8312DC922364 { get; set; }

        [StringLength(256)]
        public string Post_OccupiedSlot_8BC9B573_E5F9_6A40_BED6_8312DC922364 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_PowerStatus_0F02727E_8FDC_7AE2_7120_B3233E043DC2 { get; set; }

        [StringLength(256)]
        public string Post_PowerStatus_0F02727E_8FDC_7AE2_7120_B3233E043DC2 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
