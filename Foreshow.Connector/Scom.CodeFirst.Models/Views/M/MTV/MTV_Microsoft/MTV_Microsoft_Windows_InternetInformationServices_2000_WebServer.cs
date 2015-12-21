namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$Windows$InternetInformationServices$2000$WebServer")]
    public partial class MTV_Microsoft_Windows_InternetInformationServices_2000_WebServer
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(255)]
        public string IIS5IsolationMode_49072D21_9BFE_0316_AA65_3AB266EC58D5 { get; set; }

        public bool? LogIsUTF8_7E3113AE_733E_B76E_A93D_3C5D0E5FE5B6 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
