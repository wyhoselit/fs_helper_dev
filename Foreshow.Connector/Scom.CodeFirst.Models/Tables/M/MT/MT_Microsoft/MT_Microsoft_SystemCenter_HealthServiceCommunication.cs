namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$HealthServiceCommunication")]
    public partial class MT_Microsoft_SystemCenter_HealthServiceCommunication
    {
        [Key]
        public Guid RelationshipId { get; set; }

        public int? NetworkTimeout_7D5FAE77_30F7_44FD_A459_22254E5F63BB { get; set; }

        public int? HeartbeatType_F5E24ED6_1FC5_1AE8_7961_DC730DFD0945 { get; set; }

        public int? OrderOfPreference_C84BEA12_2118_81A7_1E2E_D33C12B1D6D0 { get; set; }

        public bool? CanEstablishConnectionTo_6FE8F304_CC29_35BF_FD76_419EC157B2E3 { get; set; }

        public int? MaxBytesPerSecondToSend_6CB909E1_CBD6_A318_FC22_20E6D2A90E42 { get; set; }
    }
}
