namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$Server$Storage$Controller_Log")]
    public partial class MT_Dell_Server_Storage_Controller_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_DriverVer_B742E622_655E_1D08_9F37_E807891D0776 { get; set; }

        [StringLength(256)]
        public string Post_DriverVer_B742E622_655E_1D08_9F37_E807891D0776 { get; set; }

        [StringLength(256)]
        public string Pre_SASAddress_387E2672_B99F_B368_6839_A90C1B77F111 { get; set; }

        [StringLength(256)]
        public string Post_SASAddress_387E2672_B99F_B368_6839_A90C1B77F111 { get; set; }

        [StringLength(256)]
        public string Pre_SlicedVDCapability_91A78172_EAA7_3076_8803_1B929405FDE5 { get; set; }

        [StringLength(256)]
        public string Post_SlicedVDCapability_91A78172_EAA7_3076_8803_1B929405FDE5 { get; set; }

        [StringLength(256)]
        public string Pre_EncryptionMode_4BFA8128_2354_2338_8FF1_E6F9BE10F802 { get; set; }

        [StringLength(256)]
        public string Post_EncryptionMode_4BFA8128_2354_2338_8FF1_E6F9BE10F802 { get; set; }

        [StringLength(256)]
        public string Pre_EncryptionCapability_065AAC41_1A35_2D9C_804A_EF2C10FE9D62 { get; set; }

        [StringLength(256)]
        public string Post_EncryptionCapability_065AAC41_1A35_2D9C_804A_EF2C10FE9D62 { get; set; }

        [StringLength(256)]
        public string Pre_DeviceCardSlotType_9A9898A0_8208_F823_5DC7_7E6B126AE64B { get; set; }

        [StringLength(256)]
        public string Post_DeviceCardSlotType_9A9898A0_8208_F823_5DC7_7E6B126AE64B { get; set; }

        [StringLength(256)]
        public string Pre_MinReqDriverVer_27D394B9_3A3B_8E36_3D7B_69EA370FBA09 { get; set; }

        [StringLength(256)]
        public string Post_MinReqDriverVer_27D394B9_3A3B_8E36_3D7B_69EA370FBA09 { get; set; }

        [StringLength(256)]
        public string Pre_PCIVendorID_E6071235_399E_655C_B681_60266DA79151 { get; set; }

        [StringLength(256)]
        public string Post_PCIVendorID_E6071235_399E_655C_B681_60266DA79151 { get; set; }

        [StringLength(256)]
        public string Pre_ProductName_2A222ED1_E23F_BE49_DA4B_C261C605F612 { get; set; }

        [StringLength(256)]
        public string Post_ProductName_2A222ED1_E23F_BE49_DA4B_C261C605F612 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_MinReqFirmwareVer_EAD598D5_2E97_F1D3_931D_1C315BDF2663 { get; set; }

        [StringLength(256)]
        public string Post_MinReqFirmwareVer_EAD598D5_2E97_F1D3_931D_1C315BDF2663 { get; set; }

        [StringLength(256)]
        public string Pre_CachecadeCapability_557A6D97_C31E_05C4_FA42_5F57A839978E { get; set; }

        [StringLength(256)]
        public string Post_CachecadeCapability_557A6D97_C31E_05C4_FA42_5F57A839978E { get; set; }

        [StringLength(256)]
        public string Pre_Security_C766D7BF_A898_0D82_6E61_A3419209980B { get; set; }

        [StringLength(256)]
        public string Post_Security_C766D7BF_A898_0D82_6E61_A3419209980B { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_658DE30B_203C_2240_9788_408C99CC0367 { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_658DE30B_203C_2240_9788_408C99CC0367 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_SlotID_F60B97A9_306E_A615_7A79_62BBAA024376 { get; set; }

        [StringLength(256)]
        public string Post_SlotID_F60B97A9_306E_A615_7A79_62BBAA024376 { get; set; }

        [StringLength(256)]
        public string Pre_SCSIInitiatorID_4CB122DE_38EB_0B4E_E5DD_B736C8F82222 { get; set; }

        [StringLength(256)]
        public string Post_SCSIInitiatorID_4CB122DE_38EB_0B4E_E5DD_B736C8F82222 { get; set; }

        [StringLength(256)]
        public string Pre_FirmwareVer_A6108B09_E9FD_E7A7_A6F6_4711AF524AE3 { get; set; }

        [StringLength(256)]
        public string Post_FirmwareVer_A6108B09_E9FD_E7A7_A6F6_4711AF524AE3 { get; set; }

        [StringLength(256)]
        public string Pre_DeviceCardManufacturer_115E5E3E_329C_7F0A_0DAA_0A26281172BB { get; set; }

        [StringLength(256)]
        public string Post_DeviceCardManufacturer_115E5E3E_329C_7F0A_0DAA_0A26281172BB { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
