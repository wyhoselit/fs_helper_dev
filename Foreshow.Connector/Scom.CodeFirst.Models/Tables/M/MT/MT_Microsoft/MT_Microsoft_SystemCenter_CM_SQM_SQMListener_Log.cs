namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$CM$SQM$SQMListener_Log")]
    public partial class MT_Microsoft_SystemCenter_CM_SQM_SQMListener_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? Pre_UseWindowsAuth_D2052B38_E662_54ED_89CE_193A248F52D5 { get; set; }

        public bool? Post_UseWindowsAuth_D2052B38_E662_54ED_89CE_193A248F52D5 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Protocol_C85456AE_6726_AB8B_4EDE_08DA274FB42A { get; set; }

        [StringLength(256)]
        public string Post_Protocol_C85456AE_6726_AB8B_4EDE_08DA274FB42A { get; set; }

        public int? Pre_Port_75E2F693_A225_EC71_7765_058F641A8872 { get; set; }

        public int? Post_Port_75E2F693_A225_EC71_7765_058F641A8872 { get; set; }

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
