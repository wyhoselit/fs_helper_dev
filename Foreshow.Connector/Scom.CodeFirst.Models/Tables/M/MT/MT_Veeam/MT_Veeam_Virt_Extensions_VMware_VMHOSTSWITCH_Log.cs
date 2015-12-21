namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMHOSTSWITCH_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMHOSTSWITCH_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_id_08550836_2E2E_1788_D8CE_ACE543A13A9E { get; set; }

        [StringLength(256)]
        public string Post_id_08550836_2E2E_1788_D8CE_ACE543A13A9E { get; set; }

        [StringLength(256)]
        public string Pre_folderName_D7758159_A735_6E9B_B8E5_5AB9F949630C { get; set; }

        [StringLength(256)]
        public string Post_folderName_D7758159_A735_6E9B_B8E5_5AB9F949630C { get; set; }

        [StringLength(256)]
        public string Pre_vMotion_42966A1F_C4D3_2285_3EDD_A964B5F6D1E9 { get; set; }

        [StringLength(256)]
        public string Post_vMotion_42966A1F_C4D3_2285_3EDD_A964B5F6D1E9 { get; set; }

        [StringLength(256)]
        public string Pre_managementTraffic_4D0AFD35_B5CF_FD28_0DB5_6645CEA13108 { get; set; }

        [StringLength(256)]
        public string Post_managementTraffic_4D0AFD35_B5CF_FD28_0DB5_6645CEA13108 { get; set; }

        [StringLength(256)]
        public string Pre_faultToleranceLogging_1CFF51E2_BB3B_5703_0E2E_B17E653650AE { get; set; }

        [StringLength(256)]
        public string Post_faultToleranceLogging_1CFF51E2_BB3B_5703_0E2E_B17E653650AE { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_vCenterName_1469EFFC_ABBE_F788_CB4E_399669F332D2 { get; set; }

        [StringLength(256)]
        public string Post_vCenterName_1469EFFC_ABBE_F788_CB4E_399669F332D2 { get; set; }

        [StringLength(256)]
        public string Pre_hostName_814BDD12_195C_1FB5_432C_1F855BDE368D { get; set; }

        [StringLength(256)]
        public string Post_hostName_814BDD12_195C_1FB5_432C_1F855BDE368D { get; set; }

        [StringLength(256)]
        public string Pre_datacenterName_A0EAC7A7_D719_8F15_BFF8_9A61CD6B9B9E { get; set; }

        [StringLength(256)]
        public string Post_datacenterName_A0EAC7A7_D719_8F15_BFF8_9A61CD6B9B9E { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public int? Pre_numPorts_1C27494E_915A_0A8D_7CE7_75D838EA7DD6 { get; set; }

        public int? Post_numPorts_1C27494E_915A_0A8D_7CE7_75D838EA7DD6 { get; set; }

        [StringLength(256)]
        public string Pre_vSwitchName_159571BC_506E_8EA7_3214_3AAF60B06061 { get; set; }

        [StringLength(256)]
        public string Post_vSwitchName_159571BC_506E_8EA7_3214_3AAF60B06061 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
