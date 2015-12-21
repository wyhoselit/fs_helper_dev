namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$FeatureManagement$DMSInstallBase_Log")]
    public partial class MT_Dell_FeatureManagement_DMSInstallBase_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_dmsCurrentVersion_09C6392B_FAFE_801E_BD74_131CC91893C6 { get; set; }

        [StringLength(256)]
        public string Post_dmsCurrentVersion_09C6392B_FAFE_801E_BD74_131CC91893C6 { get; set; }

        [StringLength(256)]
        public string Pre_mgmtServerId_24580DBB_4AE6_A6AC_FAFD_68CCE2139285 { get; set; }

        [StringLength(256)]
        public string Post_mgmtServerId_24580DBB_4AE6_A6AC_FAFD_68CCE2139285 { get; set; }

        [StringLength(256)]
        public string Pre_dmsInstallationPath_E602628E_16A3_9AD7_5809_96D43D9AB608 { get; set; }

        [StringLength(256)]
        public string Post_dmsInstallationPath_E602628E_16A3_9AD7_5809_96D43D9AB608 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_ManagementServer_095CF705_3570_BEF1_8990_38B14B69BC2C { get; set; }

        [StringLength(256)]
        public string Post_ManagementServer_095CF705_3570_BEF1_8990_38B14B69BC2C { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
