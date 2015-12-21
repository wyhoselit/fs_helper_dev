namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$ManagementConfigurationService")]
    public partial class MTV_Microsoft_SystemCenter_ManagementConfigurationService
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(1000)]
        public string Description_EE27B9EE_18AB_E2E3_D4CA_F0EFA702A463 { get; set; }

        [StringLength(256)]
        public string DisplayName_D445248D_CBE1_9C0D_FA7C_8CBCDD91DB5E { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ServiceName_7CA37376_3C78_6543_8575_5D8BB29F3880 { get; set; }

        [StringLength(256)]
        public string ServiceProcessName_626BBC3A_7B19_B10C_1BA6_0753BDC334C4 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
