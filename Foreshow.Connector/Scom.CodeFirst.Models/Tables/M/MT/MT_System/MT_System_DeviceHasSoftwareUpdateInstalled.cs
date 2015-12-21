namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$DeviceHasSoftwareUpdateInstalled")]
    public partial class MT_System_DeviceHasSoftwareUpdateInstalled
    {
        [Key]
        public Guid RelationshipId { get; set; }

        public Guid? InstallStatus_B9EF62AC_E4B8_A536_2DAC_12302C2A729D { get; set; }
    }
}
