namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$Windows$Server$ClusterSharedVolumeMonitoring$ClusterSharedVolume")]
    public partial class MTV_Microsoft_Windows_Server_ClusterSharedVolumeMonitoring_ClusterSharedVolume
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ClusterName_C21EBC37_36E4_0071_1401_B3B0D90A4D66 { get; set; }

        public int? PartitionSize_9E40B4EE_4BB2_07F4_CCA3_D66611B07E08 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ClusterSharedVolumeName_AF22FFAC_6442_9E44_FAFE_BD9FC40816B2 { get; set; }

        [StringLength(256)]
        public string PartitionFileSystem_7A412CC8_B7D1_0D88_505C_60AD9EC80F91 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string VolumeLabel_F3787C0A_F4A1_4BE4_CE1E_5E4A64D8BCD3 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string PartitionName_C4FC13D8_8F72_D8ED_59B2_F6B77E5B1CED { get; set; }

        [StringLength(256)]
        public string FriendlyVolumeName_00A7CEE9_8592_B97B_DEE0_9B284B3EDC90 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
