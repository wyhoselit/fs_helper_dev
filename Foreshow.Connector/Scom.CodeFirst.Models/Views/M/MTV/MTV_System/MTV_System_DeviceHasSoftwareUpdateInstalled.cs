namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$DeviceHasSoftwareUpdateInstalled")]
    public partial class MTV_System_DeviceHasSoftwareUpdateInstalled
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

        public Guid? InstallStatus_B9EF62AC_E4B8_A536_2DAC_12302C2A729D { get; set; }
    }
}
