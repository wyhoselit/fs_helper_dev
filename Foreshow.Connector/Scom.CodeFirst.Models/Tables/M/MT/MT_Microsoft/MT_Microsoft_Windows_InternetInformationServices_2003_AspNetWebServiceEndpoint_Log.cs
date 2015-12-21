namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$InternetInformationServices$2003$AspNetWebServiceEndpoint_Log")]
    public partial class MT_Microsoft_Windows_InternetInformationServices_2003_AspNetWebServiceEndpoint_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_ApplicationVRoot_131BFE12_9D2A_A5F1_8D98_9407B4818963 { get; set; }

        [StringLength(256)]
        public string Post_ApplicationVRoot_131BFE12_9D2A_A5F1_8D98_9407B4818963 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_IISApplicationName_F8F95767_A354_976F_C460_A1A631EABA45 { get; set; }

        [StringLength(256)]
        public string Post_IISApplicationName_F8F95767_A354_976F_C460_A1A631EABA45 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_Name_15683D96_1237_966C_E2FC_6B27D422D8BB { get; set; }

        [StringLength(256)]
        public string Post_Name_15683D96_1237_966C_E2FC_6B27D422D8BB { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
