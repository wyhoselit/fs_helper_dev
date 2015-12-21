namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$Server$BIOS")]
    public partial class MTV_Dell_Server_BIOS
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string CurrentLanguage_64B36974_F3D0_3140_08B2_2521EF1AD748 { get; set; }

        [StringLength(256)]
        public string Manufacturer_0A30455C_25F0_7693_32A9_6B0FFBC46BD9 { get; set; }

        [StringLength(256)]
        public string Name_D04341A7_1512_2043_236C_6C38ADB8D9C2 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string PrimaryBIOS_B01BFDDD_CDAE_E726_8A77_2F1D5A65C7B2 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string SerialNumber_8D6FB321_CD62_6A21_0FBB_250AA6B73954 { get; set; }

        [StringLength(256)]
        public string SMBIOSBIOSVersion_E9A59BD8_B331_640C_8F5B_2AF04CF9E424 { get; set; }

        [StringLength(256)]
        public string SMBIOSMajorVersion_210B67B7_9880_6435_28BF_EC0BB91E9937 { get; set; }

        [StringLength(256)]
        public string SMBIOSMinorVersion_FE7ADDEA_23F8_5BE9_6FD3_D11881ADDB2C { get; set; }

        [StringLength(256)]
        public string SMBIOSPresent_0C39118A_8F26_F9F3_0A70_2FCD2D955AE1 { get; set; }

        [StringLength(256)]
        public string UID_13146A0F_BAF2_6D95_6F4D_976B40AD1DFB { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
