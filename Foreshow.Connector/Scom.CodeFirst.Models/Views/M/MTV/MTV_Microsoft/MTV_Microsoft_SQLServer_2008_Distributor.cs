namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SQLServer$2008$Distributor")]
    public partial class MTV_Microsoft_SQLServer_2008_Distributor
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string Account_8F615106_F2D9_3CB8_44C7_12DBEFDF777B { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Directory_EB9B03E7_3599_0122_934B_6536A40AEDB8 { get; set; }

        [StringLength(256)]
        public string DistributionDB_3F14F425_0F9D_4533_1DEE_A9566E5C2438 { get; set; }

        public bool? DistributionDBInstalled_6E31852A_1056_FB2D_ECEB_3AFB7EE41274 { get; set; }

        [StringLength(256)]
        public string DistributionServer_4C779DD5_B09C_3DFE_6348_6507A19F9D39 { get; set; }

        public bool? HasRemoteDistributionPublisher_AF5DBAA5_0977_E98E_FEC0_6AF47EEADEBC { get; set; }

        public bool? IsDistributionPublisher_4A75029E_E690_CF6D_72B3_7EC8F37CBBD5 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string InstanceName_A68A1C86_3B63_5DE5_A6B7_6605E25C3CE1 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
