namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$WindowsServer$Server")]
    public partial class MTV_Dell_WindowsServer_Server
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string AddOMSAURL1_97DB7F2A_3086_255F_38BF_4360D963C7FA { get; set; }

        [StringLength(256)]
        public string AddOMSAURL2_25AB8DE1_7C1D_148B_DD79_806B4798B9B0 { get; set; }

        [StringLength(256)]
        public string AddOMSAURL3_6150350C_C08D_0649_D90E_BDE1337FC545 { get; set; }

        [StringLength(256)]
        public string AddOMSAURL4_655AAEBC_75B4_E905_8837_F4EC8456475F { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string AssetTag_C608BC7B_4D5E_9345_132C_8B02E0401EB8 { get; set; }

        [StringLength(256)]
        public string BIOSVersion_3EA1445D_9D9C_B3C3_7A8B_DC9481AD00E7 { get; set; }

        [StringLength(256)]
        public string CardDeviceStorageSize_FA44CD1C_4652_F7C2_B0AC_123431A5FD49 { get; set; }

        [StringLength(256)]
        public string ChassisServiceTag_7E34E737_459C_17A4_BB7B_346DCA21C201 { get; set; }

        [StringLength(256)]
        public string Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string ExpressServiceCode_D8D44CDB_0BF0_784C_CDB8_5377C603715B { get; set; }

        [StringLength(256)]
        public string IPAddress_A25825C9_4865_CD79_16F0_7463A78F8BC8 { get; set; }

        [StringLength(256)]
        public string Model_8CCAD6D9_2B63_01DB_BD19_3AF5A0F7E019 { get; set; }

        [StringLength(256)]
        public string Name_4C76A76A_1C63_4F95_77AD_13CCC16904C2 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string OMSAURL_11E7B0E6_A886_C04A_F56F_CD929FC092A7 { get; set; }

        [StringLength(256)]
        public string OMSAVersion_7A94A0B4_2CF4_1C68_F765_61AE175E4016 { get; set; }

        [StringLength(256)]
        public string OperatingSystem_1E5459AC_784C_401A_0A30_8A7B8245DF15 { get; set; }

        [StringLength(256)]
        public string OperatingSystemVersion_99411809_7C5A_AF9A_426A_D2F88430265E { get; set; }

        [StringLength(256)]
        public string RACURL_6C2BB694_86B6_7200_5683_5D1138C4ADE7 { get; set; }

        [StringLength(256)]
        public string RemoteAccessIP_67C23FD3_F1F1_DC46_455F_49F49489DB2F { get; set; }

        [StringLength(256)]
        public string ServerType_76CA6851_B498_0BF8_1D85_74F5DD2B031B { get; set; }

        [StringLength(256)]
        public string ServiceTag_CE3D6829_E53E_03B8_CF8E_39B17A92737E { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
