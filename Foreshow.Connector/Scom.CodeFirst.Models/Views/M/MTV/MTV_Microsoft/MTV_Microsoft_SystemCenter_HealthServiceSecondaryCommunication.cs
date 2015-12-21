namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$HealthServiceSecondaryCommunication")]
    public partial class MTV_Microsoft_SystemCenter_HealthServiceSecondaryCommunication
    {
        [Key]
        [Column(Order = 0)]
        public Guid RelationshipId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid SourceTypeId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid TargetTypeId { get; set; }

        public bool? CanEstablishConnectionTo_55FCC078_F8C5_B3E6_2A0D_8296E5A2405A { get; set; }

        public int? HeartbeatType_20CEFE03_897A_773D_37A4_ED29D781C3B4 { get; set; }

        public int? MaxBytesPerSecondToSend_C4A8DD09_D600_D29E_5C4B_D62D4D10EFA1 { get; set; }

        public int? NetworkTimeout_CEEF670F_E305_6E78_0982_7E916F3C3961 { get; set; }

        public int? OrderOfPreference_57036695_96A4_CD5A_FC64_4628D7040C53 { get; set; }
    }
}
