namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$WindowsServer$EnclosurePhysicalDisk")]
    public partial class MTV_Dell_WindowsServer_EnclosurePhysicalDisk
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string AvailableRaidDiskSpace_5CB0BF66_4966_0EF6_AB07_7D28530BF5A3 { get; set; }

        [StringLength(256)]
        public string CapableSpeed_3BD97854_01F7_56E0_B6E3_396BAB1481BD { get; set; }

        [StringLength(256)]
        public string Capacity_81C58079_B730_D6FE_A160_CFCE1FE170ED { get; set; }

        [StringLength(256)]
        public string HotSpare_C91A807A_0601_1F8A_FFC3_CF26D3D416E7 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ID_41C22FD0_43CD_F44D_ED2D_21FE5159245A { get; set; }

        [StringLength(256)]
        public string ManufactureDay_F7004698_1CE4_0078_C2D6_BD09F2215208 { get; set; }

        [StringLength(256)]
        public string ManufactureWeek_13FDDA52_D12E_C32C_FEF0_2CC1ADC74F63 { get; set; }

        [StringLength(256)]
        public string ManufactureYear_5E524F4C_42C9_044F_0FA5_8D7902EEFD8C { get; set; }

        [StringLength(256)]
        public string MediaType_1A9D965A_3B50_FA5D_80A6_33E17C5B4976 { get; set; }

        [StringLength(256)]
        public string NegotiatedSpeed_F7BF57ED_DC50_CBB6_B65E_0DC709B237DB { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ProductID_5A734303_7A3D_1336_4956_832E6895DC0A { get; set; }

        [StringLength(256)]
        public string Revision_A3BCC651_8C01_9C4F_55FC_BB5EE96CCC88 { get; set; }

        [StringLength(256)]
        public string SASAddress_E4B299D1_D19E_A561_6DB5_18B983789BF1 { get; set; }

        [StringLength(256)]
        public string SerialNumber_3E2958BE_E5B5_D8E1_B5C1_A48E99349D1E { get; set; }

        [StringLength(256)]
        public string Type_FD6FCD4D_AF25_5EF9_D26A_B3932EBA0851 { get; set; }

        [StringLength(256)]
        public string UsedRaidDiskSpace_07C39F03_CBF2_0895_3F70_6AF736272710 { get; set; }

        [StringLength(256)]
        public string VendorID_760D0D48_B5D2_461B_0765_BBAC7F1BB81A { get; set; }

        [StringLength(256)]
        public string Number_50075292_8922_F58C_6D13_3F5BA256825F { get; set; }

        [StringLength(256)]
        public string ID_E2CC7A07_0587_453F_5780_8BB724EEA9AD { get; set; }

        [StringLength(256)]
        public string ID_29FCCA03_BAB5_386E_3CD5_473A4A06A423 { get; set; }

        [StringLength(256)]
        public string DeviceID_6BCB9D3C_B12F_50AA_FB2E_20606BE6A48F { get; set; }

        [StringLength(256)]
        public string DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
