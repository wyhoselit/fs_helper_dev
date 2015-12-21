namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$Collector_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_Collector_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_CollectorVersion_0F48AB97_EFC0_1D4E_FD4C_4475FC513418 { get; set; }

        [StringLength(256)]
        public string Post_CollectorVersion_0F48AB97_EFC0_1D4E_FD4C_4475FC513418 { get; set; }

        [StringLength(256)]
        public string Pre_monitoringGroup_28FF8082_1E64_F25F_2039_303ECD18A121 { get; set; }

        [StringLength(256)]
        public string Post_monitoringGroup_28FF8082_1E64_F25F_2039_303ECD18A121 { get; set; }

        [StringLength(256)]
        public string Pre_InstallationFolder_49B0C92A_963D_862B_9082_7E0A4BFA08EC { get; set; }

        [StringLength(256)]
        public string Post_InstallationFolder_49B0C92A_963D_862B_9082_7E0A4BFA08EC { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_virtExtService_4037B719_8633_CAD0_2DEB_12033A36ED82 { get; set; }

        [StringLength(256)]
        public string Post_virtExtService_4037B719_8633_CAD0_2DEB_12033A36ED82 { get; set; }

        [StringLength(256)]
        public string Pre_VEMServer_7FB214E1_C2FF_FB64_1DDF_AAC74B8BD999 { get; set; }

        [StringLength(256)]
        public string Post_VEMServer_7FB214E1_C2FF_FB64_1DDF_AAC74B8BD999 { get; set; }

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
