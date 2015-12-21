namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Veeam$Virt$Extensions$VMware$Collector")]
    public partial class MTV_Veeam_Virt_Extensions_VMware_Collector
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string CollectorVersion_0F48AB97_EFC0_1D4E_FD4C_4475FC513418 { get; set; }

        [StringLength(256)]
        public string InstallationFolder_49B0C92A_963D_862B_9082_7E0A4BFA08EC { get; set; }

        [StringLength(256)]
        public string monitoringGroup_28FF8082_1E64_F25F_2039_303ECD18A121 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string VEMServer_7FB214E1_C2FF_FB64_1DDF_AAC74B8BD999 { get; set; }

        [StringLength(256)]
        public string virtExtService_4037B719_8633_CAD0_2DEB_12033A36ED82 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
