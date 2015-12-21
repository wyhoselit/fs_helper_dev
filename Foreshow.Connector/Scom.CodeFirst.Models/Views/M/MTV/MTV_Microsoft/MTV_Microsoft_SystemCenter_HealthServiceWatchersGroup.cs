namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$HealthServiceWatchersGroup")]
    public partial class MTV_Microsoft_SystemCenter_HealthServiceWatchersGroup
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string RMSPrincipalName_C55B76B6_932D_E951_B102_5EB0ADF2FDBF { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string WatcherGroupName_3A30272D_FDC1_A417_66EB_2ED9B0442A15 { get; set; }
    }
}
