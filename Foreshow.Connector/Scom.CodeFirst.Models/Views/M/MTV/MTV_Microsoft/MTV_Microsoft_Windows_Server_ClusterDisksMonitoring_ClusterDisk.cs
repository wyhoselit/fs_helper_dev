namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$Windows$Server$ClusterDisksMonitoring$ClusterDisk")]
    public partial class MTV_Microsoft_Windows_Server_ClusterDisksMonitoring_ClusterDisk
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string VolumeLabel_B79CA6CC_E0B5_E3F7_A2C4_9ED80BC57359 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ClusterResourceName_B1A6F779_1F76_2A7F_35FA_8C01516ECC2D { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string PartitionFileSystem_14AE25F3_1721_07BF_FD22_6DD5C794F9E7 { get; set; }

        [StringLength(256)]
        public string PartitionName_CC9F4420_E493_4E9F_2092_86B609CA5C58 { get; set; }

        public int? PartitionSize_1C3A24FA_FACF_C21D_49C8_E7DF7920E8AB { get; set; }

        [StringLength(256)]
        public string ClusterDiskName_46259E54_08C7_1157_C876_340C7B8A7576 { get; set; }

        [StringLength(256)]
        public string ClusterName_C454FA13_21B2_C203_3B18_CF694541D8B9 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
