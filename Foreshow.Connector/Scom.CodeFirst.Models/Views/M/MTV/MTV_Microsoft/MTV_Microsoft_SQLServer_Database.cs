namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SQLServer$Database")]
    public partial class MTV_Microsoft_SQLServer_Database
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Collation_809A181A_FD64_59BA_7059_6CBD96CF227C { get; set; }

        [StringLength(256)]
        public string DatabaseAutogrow_A22E0113_78F9_212C_7F69_23B487E645F3 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DatabaseName_FCA5A57D_F870_733A_1295_697E6C3F1523 { get; set; }

        [StringLength(256)]
        public string DatabaseSize_D1EA8117_3C65_0185_5A25_0B7AA19A6904 { get; set; }

        public int? DatabaseSizeNumeric_BB1B8CA9_6F8E_DAC5_7BF3_E7E5B9B3F2C7 { get; set; }

        [StringLength(256)]
        public string LogAutogrow_F3A80511_696F_C801_03DA_A779D6AEF54C { get; set; }

        [StringLength(256)]
        public string LogSize_B7DAB46C_1809_49E5_0E7A_2EA1C959345C { get; set; }

        public int? LogSizeNumeric_B18F0881_1628_1047_3977_7E83A6141F0F { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Owner_2847D049_C51C_FDEB_5DF2_B6D9FB29C033 { get; set; }

        [StringLength(256)]
        public string RecoveryModel_C4100A39_120C_87CC_D664_DC851D2C6824 { get; set; }

        [StringLength(256)]
        public string Updateability_FB796BF2_24DE_8337_909D_CAB559AC1DF1 { get; set; }

        [StringLength(256)]
        public string UserAccess_06678D1D_05E6_4673_2D72_8ACBEC25E35B { get; set; }

        [StringLength(256)]
        public string InstanceName_A68A1C86_3B63_5DE5_A6B7_6605E25C3CE1 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
