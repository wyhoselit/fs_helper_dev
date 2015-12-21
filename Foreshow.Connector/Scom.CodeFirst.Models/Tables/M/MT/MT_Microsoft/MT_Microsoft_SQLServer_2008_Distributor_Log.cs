namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SQLServer$2008$Distributor_Log")]
    public partial class MT_Microsoft_SQLServer_2008_Distributor_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? Pre_DistributionDBInstalled_6E31852A_1056_FB2D_ECEB_3AFB7EE41274 { get; set; }

        public bool? Post_DistributionDBInstalled_6E31852A_1056_FB2D_ECEB_3AFB7EE41274 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public bool? Pre_IsDistributionPublisher_4A75029E_E690_CF6D_72B3_7EC8F37CBBD5 { get; set; }

        public bool? Post_IsDistributionPublisher_4A75029E_E690_CF6D_72B3_7EC8F37CBBD5 { get; set; }

        [StringLength(256)]
        public string Pre_DistributionServer_4C779DD5_B09C_3DFE_6348_6507A19F9D39 { get; set; }

        [StringLength(256)]
        public string Post_DistributionServer_4C779DD5_B09C_3DFE_6348_6507A19F9D39 { get; set; }

        [StringLength(256)]
        public string Pre_Directory_EB9B03E7_3599_0122_934B_6536A40AEDB8 { get; set; }

        [StringLength(256)]
        public string Post_Directory_EB9B03E7_3599_0122_934B_6536A40AEDB8 { get; set; }

        [StringLength(256)]
        public string Pre_Account_8F615106_F2D9_3CB8_44C7_12DBEFDF777B { get; set; }

        [StringLength(256)]
        public string Post_Account_8F615106_F2D9_3CB8_44C7_12DBEFDF777B { get; set; }

        [StringLength(256)]
        public string Pre_DistributionDB_3F14F425_0F9D_4533_1DEE_A9566E5C2438 { get; set; }

        [StringLength(256)]
        public string Post_DistributionDB_3F14F425_0F9D_4533_1DEE_A9566E5C2438 { get; set; }

        public bool? Pre_HasRemoteDistributionPublisher_AF5DBAA5_0977_E98E_FEC0_6AF47EEADEBC { get; set; }

        public bool? Post_HasRemoteDistributionPublisher_AF5DBAA5_0977_E98E_FEC0_6AF47EEADEBC { get; set; }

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
