namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$Server$iDRAC")]
    public partial class MTV_Dell_Server_iDRAC
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string FirmwareVersion_F4A4459F_F543_2EEC_BA67_9CB0CE0C9354 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ID_5CCCD232_B452_8C0D_4CC2_5129DEAE4E9E { get; set; }

        [StringLength(256)]
        public string LCCVersion_EE1E5FD5_E1B8_8F80_9873_BD1576E75AE4 { get; set; }

        [StringLength(256)]
        public string Model_D28A14C2_5F19_5212_4DCB_DC7D3D15DB1A { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string vFlashStorageSize_D9DC02AE_0916_2DDF_B473_4708E4E1D468 { get; set; }

        [StringLength(256)]
        public string UID_13146A0F_BAF2_6D95_6F4D_976B40AD1DFB { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
