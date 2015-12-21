namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SQLServer$2008$Publisher")]
    public partial class MTV_Microsoft_SQLServer_2008_Publisher
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string DataSource_C0ABF477_F815_C1C4_0725_C5D512CE2146 { get; set; }

        [StringLength(256)]
        public string DistributionDB_20C505C0_6BC8_5231_3087_63507839DC71 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Name_A62FD2BF_0477_A853_2F7B_6F87AB561351 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string PublisherType_80458D05_DECD_7954_FD89_C3D98D8E7FB0 { get; set; }

        [StringLength(256)]
        public string WorkingDirectory_DE1541A5_CA8C_1F81_D6BC_BA2445C0F3B7 { get; set; }

        [StringLength(256)]
        public string InstanceName_A68A1C86_3B63_5DE5_A6B7_6605E25C3CE1 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
