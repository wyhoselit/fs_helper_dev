namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$NetworkDiscoveryServer")]
    public partial class MT_System_NetworkManagement_NetworkDiscoveryServer
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public int? NumberOfPendingDiscoveredDevices_63E47DDE_E7B6_93C0_8FEC_BF53F18CB78C { get; set; }

        public int? NumberOfDevicesProcessed_37E93815_81BD_FA39_3B7F_542D1693FE04 { get; set; }

        public int? NumberOfTotalDevices_907F4E77_1283_C416_B7C7_4DEF60074EE3 { get; set; }

        public DateTime? LastExecutionTime_0B656728_C0D0_2DAB_859A_09E899A35320 { get; set; }

        public int? ConfigVersion_F08B78F0_F52E_7764_FDB5_4EEA49FE13A5 { get; set; }

        public int? NumberOfSuccessfullyDiscoveredDevices_02520595_77D1_9FE1_92CB_EFC4AF552AC3 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [Required]
        [StringLength(256)]
        public string ServerId_D22086E2_FA6C_29AF_CF8C_8598B5EAC3A3 { get; set; }

        public int? State_766BF959_986B_1467_2E20_9156965D9EF0 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
