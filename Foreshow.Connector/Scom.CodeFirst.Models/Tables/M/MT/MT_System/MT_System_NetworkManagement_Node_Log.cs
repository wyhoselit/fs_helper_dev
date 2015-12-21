namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Node_Log")]
    public partial class MT_System_NetworkManagement_Node_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_PrimaryOwnerName_DB6C813E_2C3B_6055_4A68_62680D88BC6D { get; set; }

        [StringLength(256)]
        public string Post_PrimaryOwnerName_DB6C813E_2C3B_6055_4A68_62680D88BC6D { get; set; }

        [StringLength(256)]
        public string Pre_VirtualCommunitySuffix_8171C5F0_4AF6_9F55_635C_36680516E186 { get; set; }

        [StringLength(256)]
        public string Post_VirtualCommunitySuffix_8171C5F0_4AF6_9F55_635C_36680516E186 { get; set; }

        [StringLength(256)]
        public string Pre_DeviceKey_D4E7B84A_973C_DBF0_F22B_3D2000512EF8 { get; set; }

        [StringLength(256)]
        public string Post_DeviceKey_D4E7B84A_973C_DBF0_F22B_3D2000512EF8 { get; set; }

        public int? Pre_SNMPVersion_3E123035_1664_20F4_43ED_875F388621BB { get; set; }

        public int? Post_SNMPVersion_3E123035_1664_20F4_43ED_875F388621BB { get; set; }

        [StringLength(256)]
        public string Pre_SystemObjectID_DDC9050B_19E4_170A_A3DB_5D985C0AC4E5 { get; set; }

        [StringLength(256)]
        public string Post_SystemObjectID_DDC9050B_19E4_170A_A3DB_5D985C0AC4E5 { get; set; }

        [StringLength(256)]
        public string Pre_Description_C79E2645_F509_8EEE_210C_CD6108E2364A { get; set; }

        [StringLength(256)]
        public string Post_Description_C79E2645_F509_8EEE_210C_CD6108E2364A { get; set; }

        public bool? Pre_SupportsSNMP_D84DEAD4_3A54_52C6_BE26_B43FC589D0A5 { get; set; }

        public bool? Post_SupportsSNMP_D84DEAD4_3A54_52C6_BE26_B43FC589D0A5 { get; set; }

        [StringLength(256)]
        public string Pre_Certification_770F2AEC_DBDA_C9CC_E680_0C3EB68BA002 { get; set; }

        [StringLength(256)]
        public string Post_Certification_770F2AEC_DBDA_C9CC_E680_0C3EB68BA002 { get; set; }

        [StringLength(256)]
        public string Pre_SNMPAddress_3D25AA04_B3ED_7489_F61C_6A8AD21115FE { get; set; }

        [StringLength(256)]
        public string Post_SNMPAddress_3D25AA04_B3ED_7489_F61C_6A8AD21115FE { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_PrimaryOwnerContact_D3DD3B4C_B1A6_9A2D_8FB7_CD0FEA06FB51 { get; set; }

        [StringLength(256)]
        public string Post_PrimaryOwnerContact_D3DD3B4C_B1A6_9A2D_8FB7_CD0FEA06FB51 { get; set; }

        public int? Pre_PortNumber_A11C97FA_8E78_E0B5_E057_548800987800 { get; set; }

        public int? Post_PortNumber_A11C97FA_8E78_E0B5_E057_548800987800 { get; set; }

        [StringLength(256)]
        public string Pre_Model_4BD92846_5429_2E69_6653_C6A6F7D9D484 { get; set; }

        [StringLength(256)]
        public string Post_Model_4BD92846_5429_2E69_6653_C6A6F7D9D484 { get; set; }

        [StringLength(256)]
        public string Pre_AccessMode_2E4EC094_2362_BBF8_123C_141066AD5A78 { get; set; }

        [StringLength(256)]
        public string Post_AccessMode_2E4EC094_2362_BBF8_123C_141066AD5A78 { get; set; }

        [StringLength(256)]
        public string Pre_Location_77ACB5E9_165E_2E55_4220_1A8DEE1A305E { get; set; }

        [StringLength(256)]
        public string Post_Location_77ACB5E9_165E_2E55_4220_1A8DEE1A305E { get; set; }

        [StringLength(256)]
        public string Pre_Vendor_16EE4AB2_CBCC_BAD3_B249_A56E6BF207D0 { get; set; }

        [StringLength(256)]
        public string Post_Vendor_16EE4AB2_CBCC_BAD3_B249_A56E6BF207D0 { get; set; }

        [StringLength(256)]
        public string Pre_sysName_EBD2EE76_4A80_E1A2_D2C1_615B586EAD36 { get; set; }

        [StringLength(256)]
        public string Post_sysName_EBD2EE76_4A80_E1A2_D2C1_615B586EAD36 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
