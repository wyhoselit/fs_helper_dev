namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$DeviceHasSoftwareItemInstalled")]
    public partial class MT_System_DeviceHasSoftwareItemInstalled
    {
        [Key]
        public Guid RelationshipId { get; set; }

        [StringLength(256)]
        public string SerialNumber_D803257A_E356_3566_A123_B77FA99EFEA9 { get; set; }

        [StringLength(256)]
        public string InstalledPath_597E0E4A_E47C_4D14_5DAA_9828FD2A67FC { get; set; }

        public DateTime? InstalledDate_0D2C1B7B_C79E_B8F0_E13F_071ABE9B9E2A { get; set; }
    }
}
