namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMDATA_CENTER_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMDATA_CENTER_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_vCenterName_E1575167_B3A6_417C_FEF3_0256068AA7AD { get; set; }

        [StringLength(256)]
        public string Post_vCenterName_E1575167_B3A6_417C_FEF3_0256068AA7AD { get; set; }

        [StringLength(256)]
        public string Pre_folderName_5E3051AA_72A4_86C7_9AFF_9106818D0FCC { get; set; }

        [StringLength(256)]
        public string Post_folderName_5E3051AA_72A4_86C7_9AFF_9106818D0FCC { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_datacenterName_2C0C1F98_3F48_D086_A088_3ECA61A47A0B { get; set; }

        [StringLength(256)]
        public string Post_datacenterName_2C0C1F98_3F48_D086_A088_3ECA61A47A0B { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_id_F93CA32E_D27D_1A6C_FB15_CF2ABC06CFDF { get; set; }

        [StringLength(256)]
        public string Post_id_F93CA32E_D27D_1A6C_FB15_CF2ABC06CFDF { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
