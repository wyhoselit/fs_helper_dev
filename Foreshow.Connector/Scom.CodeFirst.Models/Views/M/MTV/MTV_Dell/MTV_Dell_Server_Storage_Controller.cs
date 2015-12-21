namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$Server$Storage$Controller")]
    public partial class MTV_Dell_Server_Storage_Controller
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string CachecadeCapability_557A6D97_C31E_05C4_FA42_5F57A839978E { get; set; }

        [StringLength(256)]
        public string DeviceCardManufacturer_115E5E3E_329C_7F0A_0DAA_0A26281172BB { get; set; }

        [StringLength(256)]
        public string DeviceCardSlotType_9A9898A0_8208_F823_5DC7_7E6B126AE64B { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DeviceID_658DE30B_203C_2240_9788_408C99CC0367 { get; set; }

        [StringLength(256)]
        public string DriverVer_B742E622_655E_1D08_9F37_E807891D0776 { get; set; }

        [StringLength(256)]
        public string EncryptionCapability_065AAC41_1A35_2D9C_804A_EF2C10FE9D62 { get; set; }

        [StringLength(256)]
        public string EncryptionMode_4BFA8128_2354_2338_8FF1_E6F9BE10F802 { get; set; }

        [StringLength(256)]
        public string FirmwareVer_A6108B09_E9FD_E7A7_A6F6_4711AF524AE3 { get; set; }

        [StringLength(256)]
        public string MinReqDriverVer_27D394B9_3A3B_8E36_3D7B_69EA370FBA09 { get; set; }

        [StringLength(256)]
        public string MinReqFirmwareVer_EAD598D5_2E97_F1D3_931D_1C315BDF2663 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string PCIVendorID_E6071235_399E_655C_B681_60266DA79151 { get; set; }

        [StringLength(256)]
        public string ProductName_2A222ED1_E23F_BE49_DA4B_C261C605F612 { get; set; }

        [StringLength(256)]
        public string SASAddress_387E2672_B99F_B368_6839_A90C1B77F111 { get; set; }

        [StringLength(256)]
        public string SCSIInitiatorID_4CB122DE_38EB_0B4E_E5DD_B736C8F82222 { get; set; }

        [StringLength(256)]
        public string Security_C766D7BF_A898_0D82_6E61_A3419209980B { get; set; }

        [StringLength(256)]
        public string SlicedVDCapability_91A78172_EAA7_3076_8803_1B929405FDE5 { get; set; }

        [StringLength(256)]
        public string SlotID_F60B97A9_306E_A615_7A79_62BBAA024376 { get; set; }

        [StringLength(256)]
        public string ID_6310613B_52DC_0450_1BFF_A97FAC0DAC9F { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
