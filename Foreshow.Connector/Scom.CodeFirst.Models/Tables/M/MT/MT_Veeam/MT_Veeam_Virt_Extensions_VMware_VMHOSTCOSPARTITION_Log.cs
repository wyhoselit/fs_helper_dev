namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMHOSTCOSPARTITION_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMHOSTCOSPARTITION_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_diskSize_EF702FFB_C6B8_E344_2407_B93D7C9BDB69 { get; set; }

        [StringLength(256)]
        public string Post_diskSize_EF702FFB_C6B8_E344_2407_B93D7C9BDB69 { get; set; }

        [StringLength(256)]
        public string Pre_id_343EE437_43AD_0B48_FB82_80D4A79D2C64 { get; set; }

        [StringLength(256)]
        public string Post_id_343EE437_43AD_0B48_FB82_80D4A79D2C64 { get; set; }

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
        public string Pre_url_FBECE698_F5DD_0D5C_633D_635356BA715F { get; set; }

        [StringLength(256)]
        public string Post_url_FBECE698_F5DD_0D5C_633D_635356BA715F { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
