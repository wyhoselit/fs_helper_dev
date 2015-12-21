namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$FeatureManagement$MonitoringFeature")]
    public partial class MTV_Dell_FeatureManagement_MonitoringFeature
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string MonitoringLevel_DDD8441D_D543_0B4A_2021_B0405C79B61C { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string FeatureName_028C10DF_D5C6_D0CB_8EAA_A95D6C26C6C9 { get; set; }

        [StringLength(256)]
        public string LicensesInUse_86467F46_660F_200A_D164_E712CF9CC425 { get; set; }

        [StringLength(256)]
        public string CurrentLicenseUsage_E8A21EDA_047F_5489_796C_D0E3FBA14D2C { get; set; }

        [StringLength(256)]
        public string TotalNodeLicense_F85FC21E_722E_F77E_3DBB_6B7999E9BEA7 { get; set; }

        [StringLength(256)]
        public string Description_508161BD_4FD6_E7E5_8454_8F0448169C05 { get; set; }

        [StringLength(256)]
        public string ExtractedVersion_F52E088F_7AB2_5EEC_8AFC_83EB290A71E6 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string InUseVersion_588D01AE_3B25_0EDB_789B_EE090EF3BF03 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
