namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$Windows$InternetInformationServices$2008$AspNetWebServiceEndpoint")]
    public partial class MTV_Microsoft_Windows_InternetInformationServices_2008_AspNetWebServiceEndpoint
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ApplicationVRoot_1BC5428C_45E4_2793_5026_D290AC0456E2 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string IISApplicationName_9B71901A_8C71_1C7B_7C5B_22D16E37F26A { get; set; }

        [StringLength(256)]
        public string Name_B62FB421_A028_9063_9F17_52C8D253B4DE { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(255)]
        public string SiteID_4FAF92F9_9DB4_CAE8_F1E9_CFA1D533A3AD { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
