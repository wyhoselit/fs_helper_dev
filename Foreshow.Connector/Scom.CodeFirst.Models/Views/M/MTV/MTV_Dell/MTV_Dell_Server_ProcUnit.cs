namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$Server$ProcUnit")]
    public partial class MTV_Dell_Server_ProcUnit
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
        public string DeviceID_3B219D80_38AE_5173_828C_A53204956C08 { get; set; }

        [StringLength(256)]
        public string Family_F1DD03B0_E452_FD93_A220_1665691E77E3 { get; set; }

        [StringLength(256)]
        public string Manufacturer_8059A328_0E0F_C6A2_CFA4_FDFB780DF4BA { get; set; }

        [StringLength(256)]
        public string MaxClockSpeed_1F023EC3_E907_7F45_D38A_86EA44FADCE1 { get; set; }

        [StringLength(256)]
        public string Model_20263E91_2373_045A_35A3_415A20AD1DE3 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string NumberOfProcessorCores_65BEE547_A039_D1EA_C8D2_309D9ECAF94A { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ID_2FCBEC76_1EE2_AF14_EC12_945AFC0C9598 { get; set; }

        [StringLength(256)]
        public string UID_13146A0F_BAF2_6D95_6F4D_976B40AD1DFB { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
