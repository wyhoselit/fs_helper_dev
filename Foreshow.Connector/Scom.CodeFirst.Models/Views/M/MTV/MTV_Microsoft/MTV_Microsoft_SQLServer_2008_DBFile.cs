namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SQLServer$2008$DBFile")]
    public partial class MTV_Microsoft_SQLServer_2008_DBFile
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Drive_8368A92C_E46E_BA88_1375_CCDC6C6B9183 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string FileID_5F58B4D9_A14E_ADD9_2267_7BC1B2BBF575 { get; set; }

        [StringLength(256)]
        public string FileName_D870290C_A66A_A220_73C9_2106223D70DE { get; set; }

        [StringLength(256)]
        public string FilePath_5478A5B7_8EE3_7FD5_6DDA_3548DC0DC22F { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public double? Size_96344B6D_A619_1260_2F97_53B0D88722A2 { get; set; }

        [StringLength(256)]
        public string GroupID_A046CDB0_F5E1_EA2A_A4A6_DD15325D9341 { get; set; }

        [StringLength(256)]
        public string DatabaseName_FCA5A57D_F870_733A_1295_697E6C3F1523 { get; set; }

        [StringLength(256)]
        public string InstanceName_A68A1C86_3B63_5DE5_A6B7_6605E25C3CE1 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
