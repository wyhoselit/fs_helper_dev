namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SQLServer$2008$Publication")]
    public partial class MTV_Microsoft_SQLServer_2008_Publication
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Description_F5747351_A0E5_602B_F9CE_B9BAB85B7504 { get; set; }

        public bool? IsActive_63554B87_6D77_35DD_92B6_D87FD7614431 { get; set; }

        [StringLength(256)]
        public string Name_21BC7BAC_C055_68B9_839A_625F67239B51 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PublicationID_FD9CF7E9_F75B_1437_F468_812B820E6F7B { get; set; }

        [StringLength(256)]
        public string DatabaseName_FCA5A57D_F870_733A_1295_697E6C3F1523 { get; set; }

        [StringLength(256)]
        public string InstanceName_A68A1C86_3B63_5DE5_A6B7_6605E25C3CE1 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
