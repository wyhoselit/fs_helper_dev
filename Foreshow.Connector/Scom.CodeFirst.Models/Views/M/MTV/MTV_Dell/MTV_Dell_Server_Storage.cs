namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$Server$Storage")]
    public partial class MTV_Dell_Server_Storage
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ID_6310613B_52DC_0450_1BFF_A97FAC0DAC9F { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string RemoteAccessIP_0307737D_2FA5_F363_8277_D1022CC9AA24 { get; set; }

        [StringLength(256)]
        public string RemoteSettings_9CE3EEE2_FB5E_5AC6_FEAC_048256FC43C8 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
