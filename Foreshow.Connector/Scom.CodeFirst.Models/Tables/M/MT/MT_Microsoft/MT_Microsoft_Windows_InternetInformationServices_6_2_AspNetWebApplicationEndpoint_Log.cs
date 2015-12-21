namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$InternetInformationServices$6$2$AspNetWebApplicationEndpoint_Log")]
    public partial class MT_Microsoft_Windows_InternetInformationServices_6_2_AspNetWebApplicationEndpoint_Log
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
        public string Pre_Name_CAD1FB7E_E8CD_6262_B9D9_C418B65D777B { get; set; }

        [StringLength(256)]
        public string Post_Name_CAD1FB7E_E8CD_6262_B9D9_C418B65D777B { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_ApplicationVRoot_7678EB06_0CF3_FEDC_DDFA_E0062FF1E91C { get; set; }

        [StringLength(256)]
        public string Post_ApplicationVRoot_7678EB06_0CF3_FEDC_DDFA_E0062FF1E91C { get; set; }

        [StringLength(256)]
        public string Pre_IISApplicationName_727262F4_1988_19F0_1B6F_BF8EC9729EE5 { get; set; }

        [StringLength(256)]
        public string Post_IISApplicationName_727262F4_1988_19F0_1B6F_BF8EC9729EE5 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
