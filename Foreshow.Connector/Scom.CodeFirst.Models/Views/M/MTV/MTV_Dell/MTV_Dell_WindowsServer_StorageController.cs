namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$WindowsServer$StorageController")]
    public partial class MTV_Dell_WindowsServer_StorageController
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DeviceID_6BCB9D3C_B12F_50AA_FB2E_20606BE6A48F { get; set; }

        [StringLength(256)]
        public string DriverVer_B4A73B87_9332_593D_F240_605EE492B527 { get; set; }

        [StringLength(256)]
        public string FirmwareVer_5192CFCB_18E8_F64D_45FF_F1F00AC728A6 { get; set; }

        [StringLength(256)]
        public string MinReqDriverVer_965A2149_EA61_CD3D_DB75_8D51E1565A8D { get; set; }

        [StringLength(256)]
        public string MinReqFirmwareVer_610C2459_C1DB_F4A2_E5AD_A86CBAF28969 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string NumOfConnectors_460DE45C_FDA7_B6D0_E110_AADC69A57570 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string SCSIInitiatorID_51D7B1AA_F622_0F5D_01A5_AD8F11733B5E { get; set; }

        [StringLength(256)]
        public string SlotID_59054C92_23B3_CF01_AD06_2034C4AA5E88 { get; set; }

        [StringLength(256)]
        public string DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
