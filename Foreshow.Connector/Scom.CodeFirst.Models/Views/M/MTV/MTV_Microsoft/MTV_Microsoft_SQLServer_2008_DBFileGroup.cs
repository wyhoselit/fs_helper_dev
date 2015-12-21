namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SQLServer$2008$DBFileGroup")]
    public partial class MTV_Microsoft_SQLServer_2008_DBFileGroup
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string GroupID_A046CDB0_F5E1_EA2A_A4A6_DD15325D9341 { get; set; }

        [StringLength(256)]
        public string GroupName_089687B8_40FA_40A5_46EE_2D01704E8993 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? ReadOnly_90404D2F_673B_E9DB_4D97_E67E88484CB7 { get; set; }

        public double? Size_60353D88_4EA7_817C_D25F_FA14E1BFB9F0 { get; set; }

        [StringLength(256)]
        public string DatabaseName_FCA5A57D_F870_733A_1295_697E6C3F1523 { get; set; }

        [StringLength(256)]
        public string InstanceName_A68A1C86_3B63_5DE5_A6B7_6605E25C3CE1 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
