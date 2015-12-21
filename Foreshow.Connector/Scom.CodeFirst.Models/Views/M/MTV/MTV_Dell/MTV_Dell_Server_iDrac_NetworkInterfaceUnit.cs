namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$Server$iDrac$NetworkInterfaceUnit")]
    public partial class MTV_Dell_Server_iDrac_NetworkInterfaceUnit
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
        public string ID_4C9D6B14_432E_0636_E6E7_87B81F27F781 { get; set; }

        [StringLength(256)]
        public string IPv4Address_5FA8EF58_837A_B0DA_D863_0DF1C216F654 { get; set; }

        [StringLength(256)]
        public string IPv6Address_1FBC79A1_DAB5_B0E9_19E4_321B23D3D0ED { get; set; }

        [StringLength(256)]
        public string LinkDuplexMode_27E85DF3_0D7A_AF20_B095_7106FFED0DC2 { get; set; }

        [StringLength(256)]
        public string MACAddress_18ABC7C5_5B51_75E9_859C_208A59EAA678 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ProductName_1F2BA5CE_88AF_8F3C_1787_E88BBFF5C2CE { get; set; }

        [StringLength(256)]
        public string Speed_A5614949_E6E0_CD1F_12CB_187B202F51D9 { get; set; }

        [StringLength(256)]
        public string ID_5CCCD232_B452_8C0D_4CC2_5129DEAE4E9E { get; set; }

        [StringLength(256)]
        public string UID_13146A0F_BAF2_6D95_6F4D_976B40AD1DFB { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
