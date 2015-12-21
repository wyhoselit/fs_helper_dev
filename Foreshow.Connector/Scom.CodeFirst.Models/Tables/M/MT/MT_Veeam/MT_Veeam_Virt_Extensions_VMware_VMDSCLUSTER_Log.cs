namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMDSCLUSTER_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMDSCLUSTER_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_sdrs_A885A0FA_BE90_C5CE_7042_5DB335482501 { get; set; }

        [StringLength(256)]
        public string Post_sdrs_A885A0FA_BE90_C5CE_7042_5DB335482501 { get; set; }

        [StringLength(256)]
        public string Pre_id_B57AA42C_FD63_2FA8_914E_8B22D1932A5A { get; set; }

        [StringLength(256)]
        public string Post_id_B57AA42C_FD63_2FA8_914E_8B22D1932A5A { get; set; }

        [StringLength(256)]
        public string Pre_vCenterName_22FFD33A_85CB_741F_5F4B_1ECBC23CEB33 { get; set; }

        [StringLength(256)]
        public string Post_vCenterName_22FFD33A_85CB_741F_5F4B_1ECBC23CEB33 { get; set; }

        [StringLength(256)]
        public string Pre_datacenterName_6FC1AE54_A1A1_C24B_A538_18B996F75068 { get; set; }

        [StringLength(256)]
        public string Post_datacenterName_6FC1AE54_A1A1_C24B_A538_18B996F75068 { get; set; }

        [StringLength(256)]
        public string Pre_sioc_9CBD73E6_31CF_A508_501E_05C34A761B32 { get; set; }

        [StringLength(256)]
        public string Post_sioc_9CBD73E6_31CF_A508_501E_05C34A761B32 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_custom3_7094064A_92F8_6BA0_E96C_726D4701A422 { get; set; }

        [StringLength(256)]
        public string Post_custom3_7094064A_92F8_6BA0_E96C_726D4701A422 { get; set; }

        public double? Pre_capacity_C303BB44_D449_63F2_0356_E83B673477FC { get; set; }

        public double? Post_capacity_C303BB44_D449_63F2_0356_E83B673477FC { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_folderName_75C593F6_E525_1043_DFCE_CDA025814F53 { get; set; }

        [StringLength(256)]
        public string Post_folderName_75C593F6_E525_1043_DFCE_CDA025814F53 { get; set; }

        [StringLength(256)]
        public string Pre_type_631A1E7C_67C9_B659_809F_B711EE367E8F { get; set; }

        [StringLength(256)]
        public string Post_type_631A1E7C_67C9_B659_809F_B711EE367E8F { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_automationLevel_E24F7896_930F_AE23_028F_1DF84E511B81 { get; set; }

        [StringLength(256)]
        public string Post_automationLevel_E24F7896_930F_AE23_028F_1DF84E511B81 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
