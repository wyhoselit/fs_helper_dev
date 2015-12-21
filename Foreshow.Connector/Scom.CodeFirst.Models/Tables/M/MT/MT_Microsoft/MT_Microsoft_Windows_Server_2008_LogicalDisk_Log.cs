namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Server$2008$LogicalDisk_Log")]
    public partial class MT_Microsoft_Windows_Server_2008_LogicalDisk_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_SupportsDiskQuota_CC10078B_73F2_5F1C_848D_702461A6E043 { get; set; }

        [StringLength(256)]
        public string Post_SupportsDiskQuota_CC10078B_73F2_5F1C_848D_702461A6E043 { get; set; }

        [StringLength(256)]
        public string Pre_DriveType_67A23C3E_F435_A1B1_DE3E_D8C412E6D9D5 { get; set; }

        [StringLength(256)]
        public string Post_DriveType_67A23C3E_F435_A1B1_DE3E_D8C412E6D9D5 { get; set; }

        [StringLength(256)]
        public string Pre_Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [StringLength(256)]
        public string Post_Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [StringLength(256)]
        public string Pre_FileSystem_0D653B7C_3F9D_0EA1_6FF0_3CEF476DBED5 { get; set; }

        [StringLength(256)]
        public string Post_FileSystem_0D653B7C_3F9D_0EA1_6FF0_3CEF476DBED5 { get; set; }

        public int? Pre_SizeNumeric_749AE6FF_BCF2_0852_7B6D_CE73CA77FD8F { get; set; }

        public int? Post_SizeNumeric_749AE6FF_BCF2_0852_7B6D_CE73CA77FD8F { get; set; }

        [StringLength(256)]
        public string Pre_QuotasDisabled_005529B1_987F_9A81_87EE_06CBCB6077B3 { get; set; }

        [StringLength(256)]
        public string Post_QuotasDisabled_005529B1_987F_9A81_87EE_06CBCB6077B3 { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_SupportsFileBasedCompression_2819BCE8_85FF_1CB0_A633_93B9009ECFA3 { get; set; }

        [StringLength(256)]
        public string Post_SupportsFileBasedCompression_2819BCE8_85FF_1CB0_A633_93B9009ECFA3 { get; set; }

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
        public string Pre_Size_F703D24D_CD51_EAFE_9356_70A323192928 { get; set; }

        [StringLength(256)]
        public string Post_Size_F703D24D_CD51_EAFE_9356_70A323192928 { get; set; }

        [StringLength(256)]
        public string Pre_VolumeName_65571163_F69F_CFDB_49A1_2730285FD2A2 { get; set; }

        [StringLength(256)]
        public string Post_VolumeName_65571163_F69F_CFDB_49A1_2730285FD2A2 { get; set; }

        [StringLength(256)]
        public string Pre_Compressed_0BB40B55_74B9_3A99_0295_30D005D735C9 { get; set; }

        [StringLength(256)]
        public string Post_Compressed_0BB40B55_74B9_3A99_0295_30D005D735C9 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
