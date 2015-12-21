namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SQLServer$Database_Log")]
    public partial class MT_Microsoft_SQLServer_Database_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_DatabaseAutogrow_A22E0113_78F9_212C_7F69_23B487E645F3 { get; set; }

        [StringLength(256)]
        public string Post_DatabaseAutogrow_A22E0113_78F9_212C_7F69_23B487E645F3 { get; set; }

        [StringLength(256)]
        public string Pre_Updateability_FB796BF2_24DE_8337_909D_CAB559AC1DF1 { get; set; }

        [StringLength(256)]
        public string Post_Updateability_FB796BF2_24DE_8337_909D_CAB559AC1DF1 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_LogAutogrow_F3A80511_696F_C801_03DA_A779D6AEF54C { get; set; }

        [StringLength(256)]
        public string Post_LogAutogrow_F3A80511_696F_C801_03DA_A779D6AEF54C { get; set; }

        public int? Pre_LogSizeNumeric_B18F0881_1628_1047_3977_7E83A6141F0F { get; set; }

        public int? Post_LogSizeNumeric_B18F0881_1628_1047_3977_7E83A6141F0F { get; set; }

        [StringLength(256)]
        public string Pre_UserAccess_06678D1D_05E6_4673_2D72_8ACBEC25E35B { get; set; }

        [StringLength(256)]
        public string Post_UserAccess_06678D1D_05E6_4673_2D72_8ACBEC25E35B { get; set; }

        [StringLength(256)]
        public string Pre_Owner_2847D049_C51C_FDEB_5DF2_B6D9FB29C033 { get; set; }

        [StringLength(256)]
        public string Post_Owner_2847D049_C51C_FDEB_5DF2_B6D9FB29C033 { get; set; }

        [StringLength(256)]
        public string Pre_LogSize_B7DAB46C_1809_49E5_0E7A_2EA1C959345C { get; set; }

        [StringLength(256)]
        public string Post_LogSize_B7DAB46C_1809_49E5_0E7A_2EA1C959345C { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_DatabaseName_FCA5A57D_F870_733A_1295_697E6C3F1523 { get; set; }

        [StringLength(256)]
        public string Post_DatabaseName_FCA5A57D_F870_733A_1295_697E6C3F1523 { get; set; }

        public int? Pre_DatabaseSizeNumeric_BB1B8CA9_6F8E_DAC5_7BF3_E7E5B9B3F2C7 { get; set; }

        public int? Post_DatabaseSizeNumeric_BB1B8CA9_6F8E_DAC5_7BF3_E7E5B9B3F2C7 { get; set; }

        [StringLength(256)]
        public string Pre_DatabaseSize_D1EA8117_3C65_0185_5A25_0B7AA19A6904 { get; set; }

        [StringLength(256)]
        public string Post_DatabaseSize_D1EA8117_3C65_0185_5A25_0B7AA19A6904 { get; set; }

        [StringLength(256)]
        public string Pre_RecoveryModel_C4100A39_120C_87CC_D664_DC851D2C6824 { get; set; }

        [StringLength(256)]
        public string Post_RecoveryModel_C4100A39_120C_87CC_D664_DC851D2C6824 { get; set; }

        [StringLength(256)]
        public string Pre_Collation_809A181A_FD64_59BA_7059_6CBD96CF227C { get; set; }

        [StringLength(256)]
        public string Post_Collation_809A181A_FD64_59BA_7059_6CBD96CF227C { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
