namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SQLServer$2008$AnalysisServices")]
    public partial class MTV_Microsoft_SQLServer_2008_AnalysisServices
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Edition_CE0D639B_2F61_0A96_C6D6_DD4EF58DA7A5 { get; set; }

        [StringLength(256)]
        public string InstallPath_EFF39007_37CB_0BC5_B823_695EC03732DC { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string InstanceName_A68A1C86_3B63_5DE5_A6B7_6605E25C3CE1 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string PerformanceCounterObject_F241B936_B3F6_4468_EF8C_9243BEEA28A5 { get; set; }

        [StringLength(256)]
        public string ServiceClusterName_3DEFEF18_868E_ED8A_B80C_87EF00A9C7D7 { get; set; }

        [StringLength(256)]
        public string ServiceName_82CD1C39_7C86_1BC2_247C_D082BCCF5716 { get; set; }

        [StringLength(256)]
        public string ServicePackVersion_B440371F_DD07_6F0B_2B8C_4036A1FA3E42 { get; set; }

        [StringLength(256)]
        public string Version_597F8CA9_C4BA_181D_5A63_4A1774E3AF02 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
