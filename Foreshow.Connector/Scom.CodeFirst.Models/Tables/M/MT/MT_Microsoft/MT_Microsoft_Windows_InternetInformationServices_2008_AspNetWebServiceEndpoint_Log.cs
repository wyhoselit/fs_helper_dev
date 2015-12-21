namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$InternetInformationServices$2008$AspNetWebServiceEndpoint_Log")]
    public partial class MT_Microsoft_Windows_InternetInformationServices_2008_AspNetWebServiceEndpoint_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_IISApplicationName_9B71901A_8C71_1C7B_7C5B_22D16E37F26A { get; set; }

        [StringLength(256)]
        public string Post_IISApplicationName_9B71901A_8C71_1C7B_7C5B_22D16E37F26A { get; set; }

        [StringLength(256)]
        public string Pre_Name_B62FB421_A028_9063_9F17_52C8D253B4DE { get; set; }

        [StringLength(256)]
        public string Post_Name_B62FB421_A028_9063_9F17_52C8D253B4DE { get; set; }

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
        public string Pre_ApplicationVRoot_1BC5428C_45E4_2793_5026_D290AC0456E2 { get; set; }

        [StringLength(256)]
        public string Post_ApplicationVRoot_1BC5428C_45E4_2793_5026_D290AC0456E2 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
