namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$UnixProcess_Log")]
    public partial class MT_Microsoft_SystemCenter_UnixProcess_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_MonitoringTargetName_24968943_7ABD_FD0A_7D3F_A69767698D72 { get; set; }

        [StringLength(256)]
        public string Post_MonitoringTargetName_24968943_7ABD_FD0A_7D3F_A69767698D72 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_AlertSeverity_61F22410_589C_5634_78EF_F6389F6AB051 { get; set; }

        [StringLength(256)]
        public string Post_AlertSeverity_61F22410_589C_5634_78EF_F6389F6AB051 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? Pre_MinProcessCount_23798EE2_8EF7_FECB_7F6C_7AE64F618797 { get; set; }

        public int? Post_MinProcessCount_23798EE2_8EF7_FECB_7F6C_7AE64F618797 { get; set; }

        [StringLength(256)]
        public string Pre_ArgumentsFilterExpression_1F41F3E9_35BE_2A81_180B_A9BA6D5BD769 { get; set; }

        [StringLength(256)]
        public string Post_ArgumentsFilterExpression_1F41F3E9_35BE_2A81_180B_A9BA6D5BD769 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_ProcessName_3BA74C12_0C0F_658A_406F_3E79F2299700 { get; set; }

        [StringLength(256)]
        public string Post_ProcessName_3BA74C12_0C0F_658A_406F_3E79F2299700 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_MonitoringTargetId_B692FCD2_ECE6_B422_2988_02A4D037FBC7 { get; set; }

        [StringLength(256)]
        public string Post_MonitoringTargetId_B692FCD2_ECE6_B422_2988_02A4D037FBC7 { get; set; }

        public int? Pre_MaxProcessCount_F66FD5E4_9994_5D03_70EC_1FEC8E6CF714 { get; set; }

        public int? Post_MaxProcessCount_F66FD5E4_9994_5D03_70EC_1FEC8E6CF714 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
