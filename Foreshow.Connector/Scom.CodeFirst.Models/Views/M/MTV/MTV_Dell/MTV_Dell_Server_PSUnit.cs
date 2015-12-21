namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$Server$PSUnit")]
    public partial class MTV_Dell_Server_PSUnit
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string DetailedState_BCECEFF6_1587_1112_5DBD_FC70383E5108 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ID_7DA6FAE3_188A_90DE_4D2A_8361F078263E { get; set; }

        [StringLength(256)]
        public string IsSwitchingSupply_650237C5_0531_FA9A_E583_023C184E9782 { get; set; }

        [StringLength(256)]
        public string Manufacturer_28DDF22F_470A_9B4B_DD75_33329971730E { get; set; }

        [StringLength(256)]
        public string Model_61FE2605_7728_7DCC_7CE5_763F0B0F0D6A { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string PartNumber_2D59D4B4_73FF_5991_3714_26E56156F0A2 { get; set; }

        [StringLength(256)]
        public string SerialNumber_4A87B010_06F9_A2DD_B16F_146254D4A8BE { get; set; }

        [StringLength(256)]
        public string TotalOutputPower_5BDBBFB3_3C76_4172_8876_B139F6353A2F { get; set; }

        [StringLength(256)]
        public string Type_2991724D_1DDB_816B_2F4D_FA89335306D0 { get; set; }

        [StringLength(256)]
        public string ID_E31C6ED1_F4EA_B7EF_3CB6_6175401E7A63 { get; set; }

        [StringLength(256)]
        public string UID_13146A0F_BAF2_6D95_6F4D_976B40AD1DFB { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
