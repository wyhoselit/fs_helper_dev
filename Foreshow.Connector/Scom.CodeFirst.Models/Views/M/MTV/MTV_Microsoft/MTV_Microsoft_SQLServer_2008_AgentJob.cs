namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SQLServer$2008$AgentJob")]
    public partial class MTV_Microsoft_SQLServer_2008_AgentJob
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Category_EC007DF4_0EED_60FE_2D48_29BEAA05EB2E { get; set; }

        [StringLength(256)]
        public string Description_9F7B8296_3C3E_7AEB_A3C9_1EB0C4494043 { get; set; }

        public bool? IsEnabled_A0305E42_428A_E480_2122_33C1E0A03FC3 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string JobID_23B155FF_82A2_6CBB_34B4_7331653FC127 { get; set; }

        [StringLength(256)]
        public string Name_C1DEFDB0_DA0F_C8B0_2B2E_51A0A8C96E4A { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string OriginatingServer_93E2CA3F_18F9_5259_EB9A_1406FDE1C651 { get; set; }

        [StringLength(256)]
        public string Owner_628B24E2_8DA8_E6B8_999F_17BEC2C9D43D { get; set; }

        [StringLength(256)]
        public string ServiceName_85B37283_EE55_242B_7853_EB0353C412FF { get; set; }

        [StringLength(256)]
        public string InstanceName_A68A1C86_3B63_5DE5_A6B7_6605E25C3CE1 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
