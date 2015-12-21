namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$WindowsServer$BasicNetworkInterfaceUnit")]
    public partial class MTV_Dell_WindowsServer_BasicNetworkInterfaceUnit
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string AdapterType_35A7690D_2AFB_1A8F_8655_9B32145326E5 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Description_E4FDDE3D_5583_72E2_D9E7_0EDB8A09E44D { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DeviceID_A9D81FBD_C4D1_A8A7_E1C1_11DCE2758A52 { get; set; }

        [StringLength(256)]
        public string MACAddress_C8B7F167_1C27_3E2E_97B0_0B9C4A97B420 { get; set; }

        [StringLength(256)]
        public string Manufacturer_BA3F5C72_8C22_96CF_CA72_61947FABE648 { get; set; }

        [StringLength(256)]
        public string NetConnectionID_4CD0E26B_0803_490F_87B6_41F0E90F4F8B { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ServiceName_CEC15FD4_0E6E_6C5B_3CDE_682CEB2CB5BC { get; set; }

        [StringLength(256)]
        public string DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
