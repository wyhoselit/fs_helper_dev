namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$WindowsServer$Detailed$MemoryUnit_Log")]
    public partial class MT_Dell_WindowsServer_Detailed_MemoryUnit_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Capacity_8B538752_8682_F277_807A_AAF3557ABA8C { get; set; }

        [StringLength(256)]
        public string Post_Capacity_8B538752_8682_F277_807A_AAF3557ABA8C { get; set; }

        [StringLength(256)]
        public string Pre_MemoryType_BA5258E4_B2B2_CFE4_B540_46C22B233D5D { get; set; }

        [StringLength(256)]
        public string Post_MemoryType_BA5258E4_B2B2_CFE4_B540_46C22B233D5D { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Tag_A0D48220_2668_1555_F3AF_0411913833F6 { get; set; }

        [StringLength(256)]
        public string Post_Tag_A0D48220_2668_1555_F3AF_0411913833F6 { get; set; }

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
