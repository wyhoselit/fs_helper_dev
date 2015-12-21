namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$Server$Storage$Controller$Enclosure$TempSensor")]
    public partial class MTV_Dell_Server_Storage_Controller_Enclosure_TempSensor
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
        public string ID_A986D84C_81C6_94C5_F3B7_4E90018BBD66 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ID_E70F20CA_74EF_C4B7_C896_CF007C5A7253 { get; set; }

        [StringLength(256)]
        public string ID_BAD43B0E_E980_BED0_0AAD_1D8BAB383C32 { get; set; }

        [StringLength(256)]
        public string ID_2921787B_6112_9292_A554_4943965E9635 { get; set; }

        [StringLength(256)]
        public string ID_FBA105D8_1DEB_01B3_BD50_57A5B9BB73AE { get; set; }

        [StringLength(256)]
        public string DeviceID_658DE30B_203C_2240_9788_408C99CC0367 { get; set; }

        [StringLength(256)]
        public string ID_6310613B_52DC_0450_1BFF_A97FAC0DAC9F { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
