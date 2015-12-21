namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$SNMPAgent_Log")]
    public partial class MT_System_NetworkManagement_SNMPAgent_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_sysName_13E0462A_3B9C_0E55_7C92_02150DE4FE1F { get; set; }

        [StringLength(256)]
        public string Post_sysName_13E0462A_3B9C_0E55_7C92_02150DE4FE1F { get; set; }

        [StringLength(256)]
        public string Pre_sysLocation_AF035B93_7605_EE6E_4152_6E393FE2F3E5 { get; set; }

        [StringLength(256)]
        public string Post_sysLocation_AF035B93_7605_EE6E_4152_6E393FE2F3E5 { get; set; }

        public int? Pre_PortNumber_D45FE1A2_B67D_73F6_8BAA_F464449846F1 { get; set; }

        public int? Post_PortNumber_D45FE1A2_B67D_73F6_8BAA_F464449846F1 { get; set; }

        [StringLength(256)]
        public string Pre_sysObjectID_268F5DC5_4CE6_F9AC_19AE_81208E2C4C56 { get; set; }

        [StringLength(256)]
        public string Post_sysObjectID_268F5DC5_4CE6_F9AC_19AE_81208E2C4C56 { get; set; }

        [StringLength(256)]
        public string Pre_AgentAddress_E864D756_DC1B_85BA_0CE8_027EC8C9AD18 { get; set; }

        [StringLength(256)]
        public string Post_AgentAddress_E864D756_DC1B_85BA_0CE8_027EC8C9AD18 { get; set; }

        public int? Pre_SNMPVersion_0EC3656C_D389_D7A7_A940_851FBEF15945 { get; set; }

        public int? Post_SNMPVersion_0EC3656C_D389_D7A7_A940_851FBEF15945 { get; set; }

        [StringLength(256)]
        public string Pre_sysContact_29B3B718_5D31_44CF_347D_1CB6F62BFE4E { get; set; }

        [StringLength(256)]
        public string Post_sysContact_29B3B718_5D31_44CF_347D_1CB6F62BFE4E { get; set; }

        [StringLength(256)]
        public string Pre_sysDescr_A08BC0A9_2B3E_B166_3A9D_476E8E99E184 { get; set; }

        [StringLength(256)]
        public string Post_sysDescr_A08BC0A9_2B3E_B166_3A9D_476E8E99E184 { get; set; }

        [StringLength(256)]
        public string Pre_SeedName_F5E2B7B2_59A8_8C4E_7D16_7825A7EFAB73 { get; set; }

        [StringLength(256)]
        public string Post_SeedName_F5E2B7B2_59A8_8C4E_7D16_7825A7EFAB73 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
