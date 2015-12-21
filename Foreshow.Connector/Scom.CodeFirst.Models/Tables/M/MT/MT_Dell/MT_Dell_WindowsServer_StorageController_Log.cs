namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$WindowsServer$StorageController_Log")]
    public partial class MT_Dell_WindowsServer_StorageController_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_FirmwareVer_5192CFCB_18E8_F64D_45FF_F1F00AC728A6 { get; set; }

        [StringLength(256)]
        public string Post_FirmwareVer_5192CFCB_18E8_F64D_45FF_F1F00AC728A6 { get; set; }

        [StringLength(256)]
        public string Pre_SlotID_59054C92_23B3_CF01_AD06_2034C4AA5E88 { get; set; }

        [StringLength(256)]
        public string Post_SlotID_59054C92_23B3_CF01_AD06_2034C4AA5E88 { get; set; }

        [StringLength(256)]
        public string Pre_MinReqDriverVer_965A2149_EA61_CD3D_DB75_8D51E1565A8D { get; set; }

        [StringLength(256)]
        public string Post_MinReqDriverVer_965A2149_EA61_CD3D_DB75_8D51E1565A8D { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_6BCB9D3C_B12F_50AA_FB2E_20606BE6A48F { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_6BCB9D3C_B12F_50AA_FB2E_20606BE6A48F { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_NumOfConnectors_460DE45C_FDA7_B6D0_E110_AADC69A57570 { get; set; }

        [StringLength(256)]
        public string Post_NumOfConnectors_460DE45C_FDA7_B6D0_E110_AADC69A57570 { get; set; }

        [StringLength(256)]
        public string Pre_MinReqFirmwareVer_610C2459_C1DB_F4A2_E5AD_A86CBAF28969 { get; set; }

        [StringLength(256)]
        public string Post_MinReqFirmwareVer_610C2459_C1DB_F4A2_E5AD_A86CBAF28969 { get; set; }

        [StringLength(256)]
        public string Pre_SCSIInitiatorID_51D7B1AA_F622_0F5D_01A5_AD8F11733B5E { get; set; }

        [StringLength(256)]
        public string Post_SCSIInitiatorID_51D7B1AA_F622_0F5D_01A5_AD8F11733B5E { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_DriverVer_B4A73B87_9332_593D_F240_605EE492B527 { get; set; }

        [StringLength(256)]
        public string Post_DriverVer_B4A73B87_9332_593D_F240_605EE492B527 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
