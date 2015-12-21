namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$Server$BIOS_Log")]
    public partial class MT_Dell_Server_BIOS_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_SMBIOSMinorVersion_FE7ADDEA_23F8_5BE9_6FD3_D11881ADDB2C { get; set; }

        [StringLength(256)]
        public string Post_SMBIOSMinorVersion_FE7ADDEA_23F8_5BE9_6FD3_D11881ADDB2C { get; set; }

        [StringLength(256)]
        public string Pre_SerialNumber_8D6FB321_CD62_6A21_0FBB_250AA6B73954 { get; set; }

        [StringLength(256)]
        public string Post_SerialNumber_8D6FB321_CD62_6A21_0FBB_250AA6B73954 { get; set; }

        [StringLength(256)]
        public string Pre_SMBIOSPresent_0C39118A_8F26_F9F3_0A70_2FCD2D955AE1 { get; set; }

        [StringLength(256)]
        public string Post_SMBIOSPresent_0C39118A_8F26_F9F3_0A70_2FCD2D955AE1 { get; set; }

        [StringLength(256)]
        public string Pre_Name_D04341A7_1512_2043_236C_6C38ADB8D9C2 { get; set; }

        [StringLength(256)]
        public string Post_Name_D04341A7_1512_2043_236C_6C38ADB8D9C2 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Manufacturer_0A30455C_25F0_7693_32A9_6B0FFBC46BD9 { get; set; }

        [StringLength(256)]
        public string Post_Manufacturer_0A30455C_25F0_7693_32A9_6B0FFBC46BD9 { get; set; }

        [StringLength(256)]
        public string Pre_CurrentLanguage_64B36974_F3D0_3140_08B2_2521EF1AD748 { get; set; }

        [StringLength(256)]
        public string Post_CurrentLanguage_64B36974_F3D0_3140_08B2_2521EF1AD748 { get; set; }

        [StringLength(256)]
        public string Pre_PrimaryBIOS_B01BFDDD_CDAE_E726_8A77_2F1D5A65C7B2 { get; set; }

        [StringLength(256)]
        public string Post_PrimaryBIOS_B01BFDDD_CDAE_E726_8A77_2F1D5A65C7B2 { get; set; }

        [StringLength(256)]
        public string Pre_SMBIOSBIOSVersion_E9A59BD8_B331_640C_8F5B_2AF04CF9E424 { get; set; }

        [StringLength(256)]
        public string Post_SMBIOSBIOSVersion_E9A59BD8_B331_640C_8F5B_2AF04CF9E424 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_SMBIOSMajorVersion_210B67B7_9880_6435_28BF_EC0BB91E9937 { get; set; }

        [StringLength(256)]
        public string Post_SMBIOSMajorVersion_210B67B7_9880_6435_28BF_EC0BB91E9937 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
