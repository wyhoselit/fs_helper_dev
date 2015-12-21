namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SQLServer$2008$ReportingServices_Log")]
    public partial class MT_Microsoft_SQLServer_2008_ReportingServices_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Edition_0457E926_2307_57BA_F6A7_BEDCA39374CD { get; set; }

        [StringLength(256)]
        public string Post_Edition_0457E926_2307_57BA_F6A7_BEDCA39374CD { get; set; }

        [StringLength(256)]
        public string Pre_ServiceClusterName_036609F9_DC48_04A2_7F5F_745E18703DEF { get; set; }

        [StringLength(256)]
        public string Post_ServiceClusterName_036609F9_DC48_04A2_7F5F_745E18703DEF { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_ServicePackVersion_9E805C4D_7733_EAC6_6E78_AC8C2F965791 { get; set; }

        [StringLength(256)]
        public string Post_ServicePackVersion_9E805C4D_7733_EAC6_6E78_AC8C2F965791 { get; set; }

        [StringLength(256)]
        public string Pre_InstanceName_A68A1C86_3B63_5DE5_A6B7_6605E25C3CE1 { get; set; }

        [StringLength(256)]
        public string Post_InstanceName_A68A1C86_3B63_5DE5_A6B7_6605E25C3CE1 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_InstallPath_3DE37443_BF32_E1AC_8012_A8AA506314C8 { get; set; }

        [StringLength(256)]
        public string Post_InstallPath_3DE37443_BF32_E1AC_8012_A8AA506314C8 { get; set; }

        [StringLength(256)]
        public string Pre_Version_84B57BD2_FCAB_A73B_7CFA_C27D257CC867 { get; set; }

        [StringLength(256)]
        public string Post_Version_84B57BD2_FCAB_A73B_7CFA_C27D257CC867 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceName_05009FB4_89E0_1C10_6884_A5858D3BADEA { get; set; }

        [StringLength(256)]
        public string Post_ServiceName_05009FB4_89E0_1C10_6884_A5858D3BADEA { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
