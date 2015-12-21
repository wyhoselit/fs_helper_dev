namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMCCR_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMCCR_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_vCenterName_25F1461C_6535_654A_4A35_31FC1D3CE81D { get; set; }

        [StringLength(256)]
        public string Post_vCenterName_25F1461C_6535_654A_4A35_31FC1D3CE81D { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_id_598CE754_582E_EB8E_6BAB_96457D357250 { get; set; }

        [StringLength(256)]
        public string Post_id_598CE754_582E_EB8E_6BAB_96457D357250 { get; set; }

        [StringLength(256)]
        public string Pre_monitoringGroup_25744BF5_774F_EA40_134C_3CD425EE2810 { get; set; }

        [StringLength(256)]
        public string Post_monitoringGroup_25744BF5_774F_EA40_134C_3CD425EE2810 { get; set; }

        public double? Pre_totalStorage_CA4565D3_1E9F_E288_9F24_47782B7602FF { get; set; }

        public double? Post_totalStorage_CA4565D3_1E9F_E288_9F24_47782B7602FF { get; set; }

        [StringLength(256)]
        public string Pre_drsStatus_B559396E_0735_55A3_0CE1_854A95106EEF { get; set; }

        [StringLength(256)]
        public string Post_drsStatus_B559396E_0735_55A3_0CE1_854A95106EEF { get; set; }

        [StringLength(256)]
        public string Pre_haStatus_72DA233B_94F3_9AA0_2EF9_CF4E0BC9B2E3 { get; set; }

        [StringLength(256)]
        public string Post_haStatus_72DA233B_94F3_9AA0_2EF9_CF4E0BC9B2E3 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_folderName_18C37289_A1B1_DCFA_047E_984DA905C1D4 { get; set; }

        [StringLength(256)]
        public string Post_folderName_18C37289_A1B1_DCFA_047E_984DA905C1D4 { get; set; }

        public double? Pre_totalCpu_F6D2DB86_A69F_2697_48CF_E2CE8F193E91 { get; set; }

        public double? Post_totalCpu_F6D2DB86_A69F_2697_48CF_E2CE8F193E91 { get; set; }

        public double? Pre_totalMemory_26BB2DB4_B214_E66A_14AE_56244BD0FA9B { get; set; }

        public double? Post_totalMemory_26BB2DB4_B214_E66A_14AE_56244BD0FA9B { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_datacenterName_33C17DC7_0360_0956_3FD5_67F286DFB879 { get; set; }

        [StringLength(256)]
        public string Post_datacenterName_33C17DC7_0360_0956_3FD5_67F286DFB879 { get; set; }

        public int? Pre_numHosts_34DA9BD4_EDE7_896B_45BF_FC5D803FD19C { get; set; }

        public int? Post_numHosts_34DA9BD4_EDE7_896B_45BF_FC5D803FD19C { get; set; }

        [StringLength(256)]
        public string Pre_custom3_18329128_DAC6_0109_A8FC_52B14DB61C47 { get; set; }

        [StringLength(256)]
        public string Post_custom3_18329128_DAC6_0109_A8FC_52B14DB61C47 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
