namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMVAPP_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMVAPP_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public int? Pre_memoryReservation_9BB66A1D_7A14_E100_088E_CADB31B7E755 { get; set; }

        public int? Post_memoryReservation_9BB66A1D_7A14_E100_088E_CADB31B7E755 { get; set; }

        [StringLength(256)]
        public string Pre_memoryAllocation_50A46D76_3601_836B_0CD0_44C645573020 { get; set; }

        [StringLength(256)]
        public string Post_memoryAllocation_50A46D76_3601_836B_0CD0_44C645573020 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_cpuShares_FF9F63EA_F36B_7018_A2CE_D9287677288F { get; set; }

        [StringLength(256)]
        public string Post_cpuShares_FF9F63EA_F36B_7018_A2CE_D9287677288F { get; set; }

        [StringLength(256)]
        public string Pre_cpuLimit_F50A81D1_2235_F854_5F2E_95FDEB1CBDB7 { get; set; }

        [StringLength(256)]
        public string Post_cpuLimit_F50A81D1_2235_F854_5F2E_95FDEB1CBDB7 { get; set; }

        [StringLength(256)]
        public string Pre_id_05770BE0_CCC2_F697_87F1_ED2802D4ED79 { get; set; }

        [StringLength(256)]
        public string Post_id_05770BE0_CCC2_F697_87F1_ED2802D4ED79 { get; set; }

        [StringLength(256)]
        public string Pre_datacenterName_32B4471D_4A6D_7C5B_F9E1_699F6BF3B478 { get; set; }

        [StringLength(256)]
        public string Post_datacenterName_32B4471D_4A6D_7C5B_F9E1_699F6BF3B478 { get; set; }

        [StringLength(256)]
        public string Pre_vCenterName_9BB38D03_537E_86DD_1FC3_8B3C8612D991 { get; set; }

        [StringLength(256)]
        public string Post_vCenterName_9BB38D03_537E_86DD_1FC3_8B3C8612D991 { get; set; }

        [StringLength(256)]
        public string Pre_memoryShares_19C27D72_C23B_C63D_9DCC_E8B6606901A3 { get; set; }

        [StringLength(256)]
        public string Post_memoryShares_19C27D72_C23B_C63D_9DCC_E8B6606901A3 { get; set; }

        [StringLength(256)]
        public string Pre_custom3_1FDE8731_CAF6_6162_19C2_A695E1F56162 { get; set; }

        [StringLength(256)]
        public string Post_custom3_1FDE8731_CAF6_6162_19C2_A695E1F56162 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? Pre_cpuReservation_618AA6C3_4442_90D6_4AD4_896E62501790 { get; set; }

        public int? Post_cpuReservation_618AA6C3_4442_90D6_4AD4_896E62501790 { get; set; }

        [StringLength(256)]
        public string Pre_parentContainer_3B784893_531E_E43A_086B_0D17BE3C6E89 { get; set; }

        [StringLength(256)]
        public string Post_parentContainer_3B784893_531E_E43A_086B_0D17BE3C6E89 { get; set; }

        public int? Pre_cpuAllocation_D248245B_3F74_FBF9_B202_53EB02F03686 { get; set; }

        public int? Post_cpuAllocation_D248245B_3F74_FBF9_B202_53EB02F03686 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_memoryLimit_8C3AF1BC_39D6_1350_1184_25B8F65941A8 { get; set; }

        [StringLength(256)]
        public string Post_memoryLimit_8C3AF1BC_39D6_1350_1184_25B8F65941A8 { get; set; }

        [StringLength(256)]
        public string Pre_TaskPath_3CA670FA_C6C7_96EA_5705_24B027657C41 { get; set; }

        [StringLength(256)]
        public string Post_TaskPath_3CA670FA_C6C7_96EA_5705_24B027657C41 { get; set; }

        [StringLength(256)]
        public string Pre_clusterId_F4FFEFF8_2929_45FB_B2D8_950B320C234A { get; set; }

        [StringLength(256)]
        public string Post_clusterId_F4FFEFF8_2929_45FB_B2D8_950B320C234A { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
