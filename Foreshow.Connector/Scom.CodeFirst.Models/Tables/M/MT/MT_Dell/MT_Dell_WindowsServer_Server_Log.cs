namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$WindowsServer$Server_Log")]
    public partial class MT_Dell_WindowsServer_Server_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_AddOMSAURL4_655AAEBC_75B4_E905_8837_F4EC8456475F { get; set; }

        [StringLength(256)]
        public string Post_AddOMSAURL4_655AAEBC_75B4_E905_8837_F4EC8456475F { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [StringLength(256)]
        public string Post_Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [StringLength(256)]
        public string Pre_OperatingSystem_1E5459AC_784C_401A_0A30_8A7B8245DF15 { get; set; }

        [StringLength(256)]
        public string Post_OperatingSystem_1E5459AC_784C_401A_0A30_8A7B8245DF15 { get; set; }

        [StringLength(256)]
        public string Pre_IPAddress_A25825C9_4865_CD79_16F0_7463A78F8BC8 { get; set; }

        [StringLength(256)]
        public string Post_IPAddress_A25825C9_4865_CD79_16F0_7463A78F8BC8 { get; set; }

        [StringLength(256)]
        public string Pre_AssetTag_C608BC7B_4D5E_9345_132C_8B02E0401EB8 { get; set; }

        [StringLength(256)]
        public string Post_AssetTag_C608BC7B_4D5E_9345_132C_8B02E0401EB8 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceTag_CE3D6829_E53E_03B8_CF8E_39B17A92737E { get; set; }

        [StringLength(256)]
        public string Post_ServiceTag_CE3D6829_E53E_03B8_CF8E_39B17A92737E { get; set; }

        [StringLength(256)]
        public string Pre_ServerType_76CA6851_B498_0BF8_1D85_74F5DD2B031B { get; set; }

        [StringLength(256)]
        public string Post_ServerType_76CA6851_B498_0BF8_1D85_74F5DD2B031B { get; set; }

        [StringLength(256)]
        public string Pre_AddOMSAURL1_97DB7F2A_3086_255F_38BF_4360D963C7FA { get; set; }

        [StringLength(256)]
        public string Post_AddOMSAURL1_97DB7F2A_3086_255F_38BF_4360D963C7FA { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string Pre_RACURL_6C2BB694_86B6_7200_5683_5D1138C4ADE7 { get; set; }

        [StringLength(256)]
        public string Post_RACURL_6C2BB694_86B6_7200_5683_5D1138C4ADE7 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Model_8CCAD6D9_2B63_01DB_BD19_3AF5A0F7E019 { get; set; }

        [StringLength(256)]
        public string Post_Model_8CCAD6D9_2B63_01DB_BD19_3AF5A0F7E019 { get; set; }

        [StringLength(256)]
        public string Pre_ExpressServiceCode_D8D44CDB_0BF0_784C_CDB8_5377C603715B { get; set; }

        [StringLength(256)]
        public string Post_ExpressServiceCode_D8D44CDB_0BF0_784C_CDB8_5377C603715B { get; set; }

        [StringLength(256)]
        public string Pre_CardDeviceStorageSize_FA44CD1C_4652_F7C2_B0AC_123431A5FD49 { get; set; }

        [StringLength(256)]
        public string Post_CardDeviceStorageSize_FA44CD1C_4652_F7C2_B0AC_123431A5FD49 { get; set; }

        [StringLength(256)]
        public string Pre_AddOMSAURL2_25AB8DE1_7C1D_148B_DD79_806B4798B9B0 { get; set; }

        [StringLength(256)]
        public string Post_AddOMSAURL2_25AB8DE1_7C1D_148B_DD79_806B4798B9B0 { get; set; }

        [StringLength(256)]
        public string Pre_ChassisServiceTag_7E34E737_459C_17A4_BB7B_346DCA21C201 { get; set; }

        [StringLength(256)]
        public string Post_ChassisServiceTag_7E34E737_459C_17A4_BB7B_346DCA21C201 { get; set; }

        [StringLength(256)]
        public string Pre_AddOMSAURL3_6150350C_C08D_0649_D90E_BDE1337FC545 { get; set; }

        [StringLength(256)]
        public string Post_AddOMSAURL3_6150350C_C08D_0649_D90E_BDE1337FC545 { get; set; }

        [StringLength(256)]
        public string Pre_OMSAVersion_7A94A0B4_2CF4_1C68_F765_61AE175E4016 { get; set; }

        [StringLength(256)]
        public string Post_OMSAVersion_7A94A0B4_2CF4_1C68_F765_61AE175E4016 { get; set; }

        [StringLength(256)]
        public string Pre_OperatingSystemVersion_99411809_7C5A_AF9A_426A_D2F88430265E { get; set; }

        [StringLength(256)]
        public string Post_OperatingSystemVersion_99411809_7C5A_AF9A_426A_D2F88430265E { get; set; }

        [StringLength(256)]
        public string Pre_RemoteAccessIP_67C23FD3_F1F1_DC46_455F_49F49489DB2F { get; set; }

        [StringLength(256)]
        public string Post_RemoteAccessIP_67C23FD3_F1F1_DC46_455F_49F49489DB2F { get; set; }

        [StringLength(256)]
        public string Pre_BIOSVersion_3EA1445D_9D9C_B3C3_7A8B_DC9481AD00E7 { get; set; }

        [StringLength(256)]
        public string Post_BIOSVersion_3EA1445D_9D9C_B3C3_7A8B_DC9481AD00E7 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_Name_4C76A76A_1C63_4F95_77AD_13CCC16904C2 { get; set; }

        [StringLength(256)]
        public string Post_Name_4C76A76A_1C63_4F95_77AD_13CCC16904C2 { get; set; }

        [StringLength(256)]
        public string Pre_OMSAURL_11E7B0E6_A886_C04A_F56F_CD929FC092A7 { get; set; }

        [StringLength(256)]
        public string Post_OMSAURL_11E7B0E6_A886_C04A_F56F_CD929FC092A7 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
