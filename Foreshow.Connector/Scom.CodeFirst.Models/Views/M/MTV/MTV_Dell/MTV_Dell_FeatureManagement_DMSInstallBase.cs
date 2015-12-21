namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$FeatureManagement$DMSInstallBase")]
    public partial class MTV_Dell_FeatureManagement_DMSInstallBase
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string dmsCurrentVersion_09C6392B_FAFE_801E_BD74_131CC91893C6 { get; set; }

        [StringLength(256)]
        public string mgmtServerId_24580DBB_4AE6_A6AC_FAFD_68CCE2139285 { get; set; }

        [StringLength(256)]
        public string dmsInstallationPath_E602628E_16A3_9AD7_5809_96D43D9AB608 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string ManagementServer_095CF705_3570_BEF1_8990_38B14B69BC2C { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
