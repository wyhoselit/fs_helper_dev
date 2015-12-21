namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$EMCollector_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_EMCollector_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_monitoringGroup_647514CF_29B5_0076_2F76_7BD892F7651F { get; set; }

        [StringLength(256)]
        public string Post_monitoringGroup_647514CF_29B5_0076_2F76_7BD892F7651F { get; set; }

        [StringLength(256)]
        public string Pre_VEMServer_53C1FFEC_889B_1F46_04FE_3A3DD1BF59E8 { get; set; }

        [StringLength(256)]
        public string Post_VEMServer_53C1FFEC_889B_1F46_04FE_3A3DD1BF59E8 { get; set; }

        [StringLength(256)]
        public string Pre_virtExtService_EF6F74A7_6429_B55E_7224_DC10B8AB431C { get; set; }

        [StringLength(256)]
        public string Post_virtExtService_EF6F74A7_6429_B55E_7224_DC10B8AB431C { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_id_9FC2D9B5_14CA_0215_50EF_C27A68161A24 { get; set; }

        [StringLength(256)]
        public string Post_id_9FC2D9B5_14CA_0215_50EF_C27A68161A24 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_CollectorVersion_173329C5_4158_3AAC_A1C9_785821F10745 { get; set; }

        [StringLength(256)]
        public string Post_CollectorVersion_173329C5_4158_3AAC_A1C9_785821F10745 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
