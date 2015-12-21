namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$WindowsServer$EnclosurePhysicalDisk_Log")]
    public partial class MT_Dell_WindowsServer_EnclosurePhysicalDisk_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_CapableSpeed_3BD97854_01F7_56E0_B6E3_396BAB1481BD { get; set; }

        [StringLength(256)]
        public string Post_CapableSpeed_3BD97854_01F7_56E0_B6E3_396BAB1481BD { get; set; }

        [StringLength(256)]
        public string Pre_UsedRaidDiskSpace_07C39F03_CBF2_0895_3F70_6AF736272710 { get; set; }

        [StringLength(256)]
        public string Post_UsedRaidDiskSpace_07C39F03_CBF2_0895_3F70_6AF736272710 { get; set; }

        [StringLength(256)]
        public string Pre_MediaType_1A9D965A_3B50_FA5D_80A6_33E17C5B4976 { get; set; }

        [StringLength(256)]
        public string Post_MediaType_1A9D965A_3B50_FA5D_80A6_33E17C5B4976 { get; set; }

        [StringLength(256)]
        public string Pre_SerialNumber_3E2958BE_E5B5_D8E1_B5C1_A48E99349D1E { get; set; }

        [StringLength(256)]
        public string Post_SerialNumber_3E2958BE_E5B5_D8E1_B5C1_A48E99349D1E { get; set; }

        [StringLength(256)]
        public string Pre_SASAddress_E4B299D1_D19E_A561_6DB5_18B983789BF1 { get; set; }

        [StringLength(256)]
        public string Post_SASAddress_E4B299D1_D19E_A561_6DB5_18B983789BF1 { get; set; }

        [StringLength(256)]
        public string Pre_AvailableRaidDiskSpace_5CB0BF66_4966_0EF6_AB07_7D28530BF5A3 { get; set; }

        [StringLength(256)]
        public string Post_AvailableRaidDiskSpace_5CB0BF66_4966_0EF6_AB07_7D28530BF5A3 { get; set; }

        [StringLength(256)]
        public string Pre_ManufactureWeek_13FDDA52_D12E_C32C_FEF0_2CC1ADC74F63 { get; set; }

        [StringLength(256)]
        public string Post_ManufactureWeek_13FDDA52_D12E_C32C_FEF0_2CC1ADC74F63 { get; set; }

        [StringLength(256)]
        public string Pre_Type_FD6FCD4D_AF25_5EF9_D26A_B3932EBA0851 { get; set; }

        [StringLength(256)]
        public string Post_Type_FD6FCD4D_AF25_5EF9_D26A_B3932EBA0851 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_NegotiatedSpeed_F7BF57ED_DC50_CBB6_B65E_0DC709B237DB { get; set; }

        [StringLength(256)]
        public string Post_NegotiatedSpeed_F7BF57ED_DC50_CBB6_B65E_0DC709B237DB { get; set; }

        [StringLength(256)]
        public string Pre_HotSpare_C91A807A_0601_1F8A_FFC3_CF26D3D416E7 { get; set; }

        [StringLength(256)]
        public string Post_HotSpare_C91A807A_0601_1F8A_FFC3_CF26D3D416E7 { get; set; }

        [StringLength(256)]
        public string Pre_ManufactureYear_5E524F4C_42C9_044F_0FA5_8D7902EEFD8C { get; set; }

        [StringLength(256)]
        public string Post_ManufactureYear_5E524F4C_42C9_044F_0FA5_8D7902EEFD8C { get; set; }

        [StringLength(256)]
        public string Pre_ManufactureDay_F7004698_1CE4_0078_C2D6_BD09F2215208 { get; set; }

        [StringLength(256)]
        public string Post_ManufactureDay_F7004698_1CE4_0078_C2D6_BD09F2215208 { get; set; }

        [StringLength(256)]
        public string Pre_ProductID_5A734303_7A3D_1336_4956_832E6895DC0A { get; set; }

        [StringLength(256)]
        public string Post_ProductID_5A734303_7A3D_1336_4956_832E6895DC0A { get; set; }

        [StringLength(256)]
        public string Pre_VendorID_760D0D48_B5D2_461B_0765_BBAC7F1BB81A { get; set; }

        [StringLength(256)]
        public string Post_VendorID_760D0D48_B5D2_461B_0765_BBAC7F1BB81A { get; set; }

        [StringLength(256)]
        public string Pre_Revision_A3BCC651_8C01_9C4F_55FC_BB5EE96CCC88 { get; set; }

        [StringLength(256)]
        public string Post_Revision_A3BCC651_8C01_9C4F_55FC_BB5EE96CCC88 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_ID_41C22FD0_43CD_F44D_ED2D_21FE5159245A { get; set; }

        [StringLength(256)]
        public string Post_ID_41C22FD0_43CD_F44D_ED2D_21FE5159245A { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_Capacity_81C58079_B730_D6FE_A160_CFCE1FE170ED { get; set; }

        [StringLength(256)]
        public string Post_Capacity_81C58079_B730_D6FE_A160_CFCE1FE170ED { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
