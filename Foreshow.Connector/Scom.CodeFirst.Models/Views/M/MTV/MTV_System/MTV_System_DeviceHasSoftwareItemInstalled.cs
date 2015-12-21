namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$DeviceHasSoftwareItemInstalled")]
    public partial class MTV_System_DeviceHasSoftwareItemInstalled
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

        public DateTime? InstalledDate_0D2C1B7B_C79E_B8F0_E13F_071ABE9B9E2A { get; set; }

        [StringLength(256)]
        public string InstalledPath_597E0E4A_E47C_4D14_5DAA_9828FD2A67FC { get; set; }

        [StringLength(256)]
        public string SerialNumber_D803257A_E356_3566_A123_B77FA99EFEA9 { get; set; }
    }
}
