namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$InternetInformationServices$6$2$AspNetWebServiceEndpoint_Log")]
    public partial class MT_Microsoft_Windows_InternetInformationServices_6_2_AspNetWebServiceEndpoint_Log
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
        public string Pre_ApplicationVRoot_571F718E_9B18_D9A4_5BD3_B64E94DE228B { get; set; }

        [StringLength(256)]
        public string Post_ApplicationVRoot_571F718E_9B18_D9A4_5BD3_B64E94DE228B { get; set; }

        [StringLength(256)]
        public string Pre_Name_4774504B_EBFA_07D6_C5CF_225BB3249D27 { get; set; }

        [StringLength(256)]
        public string Post_Name_4774504B_EBFA_07D6_C5CF_225BB3249D27 { get; set; }

        [StringLength(256)]
        public string Pre_IISApplicationName_9255CB4F_4EFB_761B_DF07_6A823B8A8663 { get; set; }

        [StringLength(256)]
        public string Post_IISApplicationName_9255CB4F_4EFB_761B_DF07_6A823B8A8663 { get; set; }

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
