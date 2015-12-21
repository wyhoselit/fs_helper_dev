namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$InternetInformationServices$6$2$AspNetWebApplicationEndpoint")]
    public partial class MT_Microsoft_Windows_InternetInformationServices_6_2_AspNetWebApplicationEndpoint
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Name_CAD1FB7E_E8CD_6262_B9D9_C418B65D777B { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [Required]
        [StringLength(256)]
        public string ApplicationVRoot_7678EB06_0CF3_FEDC_DDFA_E0062FF1E91C { get; set; }

        [StringLength(256)]
        public string IISApplicationName_727262F4_1988_19F0_1B6F_BF8EC9729EE5 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
