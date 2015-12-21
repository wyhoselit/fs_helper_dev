namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Server$ClusterDisksMonitoring$ClusterDisk_Log")]
    public partial class MT_Microsoft_Windows_Server_ClusterDisksMonitoring_ClusterDisk_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_VolumeLabel_B79CA6CC_E0B5_E3F7_A2C4_9ED80BC57359 { get; set; }

        [StringLength(256)]
        public string Post_VolumeLabel_B79CA6CC_E0B5_E3F7_A2C4_9ED80BC57359 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_ClusterResourceName_B1A6F779_1F76_2A7F_35FA_8C01516ECC2D { get; set; }

        [StringLength(256)]
        public string Post_ClusterResourceName_B1A6F779_1F76_2A7F_35FA_8C01516ECC2D { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_PartitionFileSystem_14AE25F3_1721_07BF_FD22_6DD5C794F9E7 { get; set; }

        [StringLength(256)]
        public string Post_PartitionFileSystem_14AE25F3_1721_07BF_FD22_6DD5C794F9E7 { get; set; }

        [StringLength(256)]
        public string Pre_PartitionName_CC9F4420_E493_4E9F_2092_86B609CA5C58 { get; set; }

        [StringLength(256)]
        public string Post_PartitionName_CC9F4420_E493_4E9F_2092_86B609CA5C58 { get; set; }

        public int? Pre_PartitionSize_1C3A24FA_FACF_C21D_49C8_E7DF7920E8AB { get; set; }

        public int? Post_PartitionSize_1C3A24FA_FACF_C21D_49C8_E7DF7920E8AB { get; set; }

        [StringLength(256)]
        public string Pre_ClusterDiskName_46259E54_08C7_1157_C876_340C7B8A7576 { get; set; }

        [StringLength(256)]
        public string Post_ClusterDiskName_46259E54_08C7_1157_C876_340C7B8A7576 { get; set; }

        [StringLength(256)]
        public string Pre_ClusterName_C454FA13_21B2_C203_3B18_CF694541D8B9 { get; set; }

        [StringLength(256)]
        public string Post_ClusterName_C454FA13_21B2_C203_3B18_CF694541D8B9 { get; set; }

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
