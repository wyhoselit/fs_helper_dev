namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$vCenterNetwork_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_vCenterNetwork_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_version_8C486F2C_9622_DD21_F41F_6C6F01436FA7 { get; set; }

        [StringLength(256)]
        public string Post_version_8C486F2C_9622_DD21_F41F_6C6F01436FA7 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_id_B3BBA152_0013_985D_C0B4_B2D8DF7518CA { get; set; }

        [StringLength(256)]
        public string Post_id_B3BBA152_0013_985D_C0B4_B2D8DF7518CA { get; set; }

        [StringLength(256)]
        public string Pre_vCenterName_BB5981A3_FBE8_9E6D_CCEE_EF4267845A9B { get; set; }

        [StringLength(256)]
        public string Post_vCenterName_BB5981A3_FBE8_9E6D_CCEE_EF4267845A9B { get; set; }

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

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
