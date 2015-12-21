namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$Server$VoltageSensor")]
    public partial class MTV_Dell_Server_VoltageSensor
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
        public string DeviceID_56C97EEE_4C1F_023E_CBCD_3B8B2EB66325 { get; set; }

        [StringLength(256)]
        public string ElementName_3A42BA34_7241_3C3C_F020_CA380B3BA59C { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ID_78DD66FB_C7AF_D8C4_4FA7_CFD634F4FA62 { get; set; }

        [StringLength(256)]
        public string ID_0EE1C4AF_F5A2_B319_FEA3_7B20B58FCB02 { get; set; }

        [StringLength(256)]
        public string UID_13146A0F_BAF2_6D95_6F4D_976B40AD1DFB { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
