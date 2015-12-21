namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$Windows$InternetInformationServices$2003$AspNetWebApplicationEndpoint")]
    public partial class MTV_Microsoft_Windows_InternetInformationServices_2003_AspNetWebApplicationEndpoint
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ApplicationVRoot_C468956C_00CD_C9F1_3C4B_411632E99BA6 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string IISApplicationName_B7865750_D7B2_3586_177C_AFF2AAD06CE2 { get; set; }

        [StringLength(256)]
        public string Name_D5C0A6CF_719F_2DE8_9669_CC2626FAB6EB { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(255)]
        public string SiteID_4FAF92F9_9DB4_CAE8_F1E9_CFA1D533A3AD { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
