namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$ApplicationMonitoring$Net$IIS$2008$WCFWebServiceComponent_Log")]
    public partial class MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_IIS_2008_WCFWebServiceComponent_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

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
        public string Pre_ApplicationName_B7DCDE0E_1977_DA53_AD8C_93538540B654 { get; set; }

        [StringLength(256)]
        public string Post_ApplicationName_B7DCDE0E_1977_DA53_AD8C_93538540B654 { get; set; }

        [StringLength(512)]
        public string Pre_IISApplicationPath_E69B6341_81B7_0A27_CB13_34A8A7F15BAC { get; set; }

        [StringLength(512)]
        public string Post_IISApplicationPath_E69B6341_81B7_0A27_CB13_34A8A7F15BAC { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
