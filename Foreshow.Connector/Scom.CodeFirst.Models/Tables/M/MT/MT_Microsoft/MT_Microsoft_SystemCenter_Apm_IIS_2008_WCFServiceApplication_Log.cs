namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Apm$IIS$2008$WCFServiceApplication_Log")]
    public partial class MT_Microsoft_SystemCenter_Apm_IIS_2008_WCFServiceApplication_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Name_ABA8A2B4_5F0A_F881_AFDF_7365C38E7D61 { get; set; }

        [StringLength(256)]
        public string Post_Name_ABA8A2B4_5F0A_F881_AFDF_7365C38E7D61 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_ApplicationVRoot_6BAA7C54_D618_E283_C9A1_F59270F83FC8 { get; set; }

        [StringLength(256)]
        public string Post_ApplicationVRoot_6BAA7C54_D618_E283_C9A1_F59270F83FC8 { get; set; }

        [StringLength(256)]
        public string Pre_IISApplicationName_96E029F4_2722_2B10_A18A_3E08467C0C6D { get; set; }

        [StringLength(256)]
        public string Post_IISApplicationName_96E029F4_2722_2B10_A18A_3E08467C0C6D { get; set; }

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
