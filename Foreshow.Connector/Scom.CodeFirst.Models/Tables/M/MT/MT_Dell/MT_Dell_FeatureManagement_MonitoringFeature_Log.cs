namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$FeatureManagement$MonitoringFeature_Log")]
    public partial class MT_Dell_FeatureManagement_MonitoringFeature_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_MonitoringLevel_DDD8441D_D543_0B4A_2021_B0405C79B61C { get; set; }

        [StringLength(256)]
        public string Post_MonitoringLevel_DDD8441D_D543_0B4A_2021_B0405C79B61C { get; set; }

        [StringLength(256)]
        public string Pre_FeatureName_028C10DF_D5C6_D0CB_8EAA_A95D6C26C6C9 { get; set; }

        [StringLength(256)]
        public string Post_FeatureName_028C10DF_D5C6_D0CB_8EAA_A95D6C26C6C9 { get; set; }

        [StringLength(256)]
        public string Pre_LicensesInUse_86467F46_660F_200A_D164_E712CF9CC425 { get; set; }

        [StringLength(256)]
        public string Post_LicensesInUse_86467F46_660F_200A_D164_E712CF9CC425 { get; set; }

        [StringLength(256)]
        public string Pre_CurrentLicenseUsage_E8A21EDA_047F_5489_796C_D0E3FBA14D2C { get; set; }

        [StringLength(256)]
        public string Post_CurrentLicenseUsage_E8A21EDA_047F_5489_796C_D0E3FBA14D2C { get; set; }

        [StringLength(256)]
        public string Pre_TotalNodeLicense_F85FC21E_722E_F77E_3DBB_6B7999E9BEA7 { get; set; }

        [StringLength(256)]
        public string Post_TotalNodeLicense_F85FC21E_722E_F77E_3DBB_6B7999E9BEA7 { get; set; }

        [StringLength(256)]
        public string Pre_Description_508161BD_4FD6_E7E5_8454_8F0448169C05 { get; set; }

        [StringLength(256)]
        public string Post_Description_508161BD_4FD6_E7E5_8454_8F0448169C05 { get; set; }

        [StringLength(256)]
        public string Pre_ExtractedVersion_F52E088F_7AB2_5EEC_8AFC_83EB290A71E6 { get; set; }

        [StringLength(256)]
        public string Post_ExtractedVersion_F52E088F_7AB2_5EEC_8AFC_83EB290A71E6 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_InUseVersion_588D01AE_3B25_0EDB_789B_EE090EF3BF03 { get; set; }

        [StringLength(256)]
        public string Post_InUseVersion_588D01AE_3B25_0EDB_789B_EE090EF3BF03 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
