namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Cluster_Log")]
    public partial class MT_Microsoft_Windows_Cluster_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_LowestVersion_05358921_ACBD_9E42_16C7_266957EE44F2 { get; set; }

        [StringLength(256)]
        public string Post_LowestVersion_05358921_ACBD_9E42_16C7_266957EE44F2 { get; set; }

        [StringLength(256)]
        public string Pre_HighestVersion_8CD727F8_8EB6_97DC_00D0_8720EA3BC20A { get; set; }

        [StringLength(256)]
        public string Post_HighestVersion_8CD727F8_8EB6_97DC_00D0_8720EA3BC20A { get; set; }

        public bool? Pre_IsRunningMixedVersion_DCE17559_FF03_0622_2789_2A588F5142D7 { get; set; }

        public bool? Post_IsRunningMixedVersion_DCE17559_FF03_0622_2789_2A588F5142D7 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_OSVersion_3EA023B7_F70D_3284_71CE_6B287C837724 { get; set; }

        [StringLength(256)]
        public string Post_OSVersion_3EA023B7_F70D_3284_71CE_6B287C837724 { get; set; }

        [StringLength(256)]
        public string Pre_VendorId_DEBEA97A_8F13_7D76_4E90_058CC52FB62A { get; set; }

        [StringLength(256)]
        public string Post_VendorId_DEBEA97A_8F13_7D76_4E90_058CC52FB62A { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_Name_2AAEC7A7_E01E_B420_2933_FFCB7C8DCD07 { get; set; }

        [StringLength(256)]
        public string Post_Name_2AAEC7A7_E01E_B420_2933_FFCB7C8DCD07 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
