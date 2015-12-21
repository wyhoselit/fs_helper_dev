namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMCCR")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMCCR
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string vCenterName_25F1461C_6535_654A_4A35_31FC1D3CE81D { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Required]
        [StringLength(256)]
        public string id_598CE754_582E_EB8E_6BAB_96457D357250 { get; set; }

        [StringLength(256)]
        public string monitoringGroup_25744BF5_774F_EA40_134C_3CD425EE2810 { get; set; }

        public double? totalStorage_CA4565D3_1E9F_E288_9F24_47782B7602FF { get; set; }

        [StringLength(256)]
        public string drsStatus_B559396E_0735_55A3_0CE1_854A95106EEF { get; set; }

        [StringLength(256)]
        public string haStatus_72DA233B_94F3_9AA0_2EF9_CF4E0BC9B2E3 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string folderName_18C37289_A1B1_DCFA_047E_984DA905C1D4 { get; set; }

        public double? totalCpu_F6D2DB86_A69F_2697_48CF_E2CE8F193E91 { get; set; }

        public double? totalMemory_26BB2DB4_B214_E66A_14AE_56244BD0FA9B { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string datacenterName_33C17DC7_0360_0956_3FD5_67F286DFB879 { get; set; }

        public int? numHosts_34DA9BD4_EDE7_896B_45BF_FC5D803FD19C { get; set; }

        [StringLength(256)]
        public string custom3_18329128_DAC6_0109_A8FC_52B14DB61C47 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
