namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$Windows$Server$2003$LogicalDisk")]
    public partial class MTV_Microsoft_Windows_Server_2003_LogicalDisk
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string SupportsDiskQuota_CC10078B_73F2_5F1C_848D_702461A6E043 { get; set; }

        [StringLength(256)]
        public string DriveType_67A23C3E_F435_A1B1_DE3E_D8C412E6D9D5 { get; set; }

        [StringLength(256)]
        public string Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [StringLength(256)]
        public string FileSystem_0D653B7C_3F9D_0EA1_6FF0_3CEF476DBED5 { get; set; }

        public int? SizeNumeric_749AE6FF_BCF2_0852_7B6D_CE73CA77FD8F { get; set; }

        [StringLength(256)]
        public string QuotasDisabled_005529B1_987F_9A81_87EE_06CBCB6077B3 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string SupportsFileBasedCompression_2819BCE8_85FF_1CB0_A633_93B9009ECFA3 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Name_4C76A76A_1C63_4F95_77AD_13CCC16904C2 { get; set; }

        [StringLength(256)]
        public string Size_F703D24D_CD51_EAFE_9356_70A323192928 { get; set; }

        [StringLength(256)]
        public string VolumeName_65571163_F69F_CFDB_49A1_2730285FD2A2 { get; set; }

        [StringLength(256)]
        public string Compressed_0BB40B55_74B9_3A99_0295_30D005D735C9 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
