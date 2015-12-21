namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$Topology_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_Topology_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_FileName_8A033540_F8CF_F991_5604_4BC8CAB37331 { get; set; }

        [StringLength(256)]
        public string Post_FileName_8A033540_F8CF_F991_5604_4BC8CAB37331 { get; set; }

        [StringLength(256)]
        public string Pre_id_CF5356F9_232D_859B_9909_2AF12963C4A9 { get; set; }

        [StringLength(256)]
        public string Post_id_CF5356F9_232D_859B_9909_2AF12963C4A9 { get; set; }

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
        public string Pre_vmCount_594ABDE2_2F72_5552_6640_B43563020081 { get; set; }

        [StringLength(256)]
        public string Post_vmCount_594ABDE2_2F72_5552_6640_B43563020081 { get; set; }

        [StringLength(256)]
        public string Pre_hostCount_3D8766F1_5B3E_9AAB_A062_52E1FFDA4D48 { get; set; }

        [StringLength(256)]
        public string Post_hostCount_3D8766F1_5B3E_9AAB_A062_52E1FFDA4D48 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
