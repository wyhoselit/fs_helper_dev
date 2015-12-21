namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$NetworkManagement$ApplicationService")]
    public partial class MTV_System_NetworkManagement_ApplicationService
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Description_E7EA3B1A_AE02_8090_1090_C2F5BE5F6D0E { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Key_6B335AD3_7438_BD35_BC2B_CC792CCE070D { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ServiceKey_43E7C21C_D873_B827_B190_B919D5B798B9 { get; set; }

        [StringLength(256)]
        public string AgentAddress_E864D756_DC1B_85BA_0CE8_027EC8C9AD18 { get; set; }

        public int? PortNumber_D45FE1A2_B67D_73F6_8BAA_F464449846F1 { get; set; }

        [StringLength(256)]
        public string SeedName_F5E2B7B2_59A8_8C4E_7D16_7825A7EFAB73 { get; set; }

        public int? SNMPVersion_0EC3656C_D389_D7A7_A940_851FBEF15945 { get; set; }

        [StringLength(256)]
        public string sysContact_29B3B718_5D31_44CF_347D_1CB6F62BFE4E { get; set; }

        [StringLength(256)]
        public string sysDescr_A08BC0A9_2B3E_B166_3A9D_476E8E99E184 { get; set; }

        [StringLength(256)]
        public string sysLocation_AF035B93_7605_EE6E_4152_6E393FE2F3E5 { get; set; }

        [StringLength(256)]
        public string sysName_13E0462A_3B9C_0E55_7C92_02150DE4FE1F { get; set; }

        [StringLength(256)]
        public string sysObjectID_268F5DC5_4CE6_F9AC_19AE_81208E2C4C56 { get; set; }

        [StringLength(256)]
        public string Index_CDA043DC_BCBD_A179_9D3B_AB51129B9448 { get; set; }

        [StringLength(256)]
        public string RouterID_BF6BCB26_F09B_EB30_807A_020C8ABA3531 { get; set; }

        [StringLength(256)]
        public string DeviceKey_D4E7B84A_973C_DBF0_F22B_3D2000512EF8 { get; set; }
    }
}
