namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$Server$MemoryUnit")]
    public partial class MTV_Dell_Server_MemoryUnit
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Capacity_07F0C169_60E6_6CB8_115C_3F9875B9E7A0 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ID_664BE3AF_6D0A_E36B_49D7_6A774C7E42FA { get; set; }

        [StringLength(256)]
        public string Manufacturer_4F1A86A3_AFB5_4E17_3EBA_719AA4218023 { get; set; }

        [StringLength(256)]
        public string MemoryType_7EFA47C2_2E96_5249_BA86_4C2D3D4CE688 { get; set; }

        [StringLength(256)]
        public string Model_D3EB3877_647B_D8A8_7EB1_FF8F56D852D1 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string PartNumber_7BB76115_6619_7BCE_6F0B_5A1A7BD8414C { get; set; }

        [StringLength(256)]
        public string SerialNumber_35B811BC_7ED1_0FF4_B731_F54481FF6657 { get; set; }

        [StringLength(256)]
        public string Speed_50F0A4A5_CA2B_7D42_AE64_7C56985E89A8 { get; set; }

        [StringLength(256)]
        public string ID_FC06C3F2_C7A6_E508_C147_699641927642 { get; set; }

        [StringLength(256)]
        public string UID_13146A0F_BAF2_6D95_6F4D_976B40AD1DFB { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
