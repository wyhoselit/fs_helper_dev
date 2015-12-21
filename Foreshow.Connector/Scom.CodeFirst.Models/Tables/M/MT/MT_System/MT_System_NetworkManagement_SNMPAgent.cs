namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$SNMPAgent")]
    public partial class MT_System_NetworkManagement_SNMPAgent
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string sysName_13E0462A_3B9C_0E55_7C92_02150DE4FE1F { get; set; }

        [StringLength(256)]
        public string sysLocation_AF035B93_7605_EE6E_4152_6E393FE2F3E5 { get; set; }

        public int? PortNumber_D45FE1A2_B67D_73F6_8BAA_F464449846F1 { get; set; }

        [StringLength(256)]
        public string sysObjectID_268F5DC5_4CE6_F9AC_19AE_81208E2C4C56 { get; set; }

        [StringLength(256)]
        public string AgentAddress_E864D756_DC1B_85BA_0CE8_027EC8C9AD18 { get; set; }

        public int? SNMPVersion_0EC3656C_D389_D7A7_A940_851FBEF15945 { get; set; }

        [StringLength(256)]
        public string sysContact_29B3B718_5D31_44CF_347D_1CB6F62BFE4E { get; set; }

        [StringLength(256)]
        public string sysDescr_A08BC0A9_2B3E_B166_3A9D_476E8E99E184 { get; set; }

        [StringLength(256)]
        public string SeedName_F5E2B7B2_59A8_8C4E_7D16_7825A7EFAB73 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
