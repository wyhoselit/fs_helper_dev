namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$InternetInformationServices$2008$AspNetWebApplicationEndpoint_Log")]
    public partial class MT_Microsoft_Windows_InternetInformationServices_2008_AspNetWebApplicationEndpoint_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_ApplicationVRoot_CACCDDFE_9636_36BA_4DE9_1C4B307A89D0 { get; set; }

        [StringLength(256)]
        public string Post_ApplicationVRoot_CACCDDFE_9636_36BA_4DE9_1C4B307A89D0 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_Name_376B2894_A8FD_49DA_F3F4_81EA0371102C { get; set; }

        [StringLength(256)]
        public string Post_Name_376B2894_A8FD_49DA_F3F4_81EA0371102C { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_IISApplicationName_F9716BD5_032B_76BC_7EAA_32E9B3C62FE6 { get; set; }

        [StringLength(256)]
        public string Post_IISApplicationName_F9716BD5_032B_76BC_7EAA_32E9B3C62FE6 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
