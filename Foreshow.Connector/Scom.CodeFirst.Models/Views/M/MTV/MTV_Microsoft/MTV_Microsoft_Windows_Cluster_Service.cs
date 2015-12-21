namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$Windows$Cluster$Service")]
    public partial class MTV_Microsoft_Windows_Cluster_Service
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? ProxyingEnabled_0B840E0D_4024_FB04_469F_17B33F16CF19 { get; set; }

        [StringLength(256)]
        public string ServiceName_846CF5BE_8692_22FC_B713_FE99B20EC60E { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
