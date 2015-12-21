namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$InternetInformationServices$2003$AspNetWebApplicationEndpoint_Log")]
    public partial class MT_Microsoft_Windows_InternetInformationServices_2003_AspNetWebApplicationEndpoint_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_ApplicationVRoot_C468956C_00CD_C9F1_3C4B_411632E99BA6 { get; set; }

        [StringLength(256)]
        public string Post_ApplicationVRoot_C468956C_00CD_C9F1_3C4B_411632E99BA6 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Name_D5C0A6CF_719F_2DE8_9669_CC2626FAB6EB { get; set; }

        [StringLength(256)]
        public string Post_Name_D5C0A6CF_719F_2DE8_9669_CC2626FAB6EB { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_IISApplicationName_B7865750_D7B2_3586_177C_AFF2AAD06CE2 { get; set; }

        [StringLength(256)]
        public string Post_IISApplicationName_B7865750_D7B2_3586_177C_AFF2AAD06CE2 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
