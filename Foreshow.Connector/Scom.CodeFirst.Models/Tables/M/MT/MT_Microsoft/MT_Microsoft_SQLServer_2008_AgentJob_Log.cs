namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SQLServer$2008$AgentJob_Log")]
    public partial class MT_Microsoft_SQLServer_2008_AgentJob_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_OriginatingServer_93E2CA3F_18F9_5259_EB9A_1406FDE1C651 { get; set; }

        [StringLength(256)]
        public string Post_OriginatingServer_93E2CA3F_18F9_5259_EB9A_1406FDE1C651 { get; set; }

        [StringLength(256)]
        public string Pre_JobID_23B155FF_82A2_6CBB_34B4_7331653FC127 { get; set; }

        [StringLength(256)]
        public string Post_JobID_23B155FF_82A2_6CBB_34B4_7331653FC127 { get; set; }

        [StringLength(256)]
        public string Pre_Category_EC007DF4_0EED_60FE_2D48_29BEAA05EB2E { get; set; }

        [StringLength(256)]
        public string Post_Category_EC007DF4_0EED_60FE_2D48_29BEAA05EB2E { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Name_C1DEFDB0_DA0F_C8B0_2B2E_51A0A8C96E4A { get; set; }

        [StringLength(256)]
        public string Post_Name_C1DEFDB0_DA0F_C8B0_2B2E_51A0A8C96E4A { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public bool? Pre_IsEnabled_A0305E42_428A_E480_2122_33C1E0A03FC3 { get; set; }

        public bool? Post_IsEnabled_A0305E42_428A_E480_2122_33C1E0A03FC3 { get; set; }

        [StringLength(256)]
        public string Pre_Description_9F7B8296_3C3E_7AEB_A3C9_1EB0C4494043 { get; set; }

        [StringLength(256)]
        public string Post_Description_9F7B8296_3C3E_7AEB_A3C9_1EB0C4494043 { get; set; }

        [StringLength(256)]
        public string Pre_Owner_628B24E2_8DA8_E6B8_999F_17BEC2C9D43D { get; set; }

        [StringLength(256)]
        public string Post_Owner_628B24E2_8DA8_E6B8_999F_17BEC2C9D43D { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
