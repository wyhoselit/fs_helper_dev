namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMHOSTADAPTER_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMHOSTADAPTER_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_type_1D7760DE_D03E_C946_822B_29B60CAD7BBC { get; set; }

        [StringLength(256)]
        public string Post_type_1D7760DE_D03E_C946_822B_29B60CAD7BBC { get; set; }

        [StringLength(256)]
        public string Pre_model_29E71D4D_914D_0F54_2907_F012D5FD7664 { get; set; }

        [StringLength(256)]
        public string Post_model_29E71D4D_914D_0F54_2907_F012D5FD7664 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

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
        public string Pre_hostName_B6FB1DEF_3356_E957_D38E_510A1AB1B8F6 { get; set; }

        [StringLength(256)]
        public string Post_hostName_B6FB1DEF_3356_E957_D38E_510A1AB1B8F6 { get; set; }

        [StringLength(256)]
        public string Pre_id_CD5B0993_6A1E_A7BB_D6BE_F1C50BD524B6 { get; set; }

        [StringLength(256)]
        public string Post_id_CD5B0993_6A1E_A7BB_D6BE_F1C50BD524B6 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
