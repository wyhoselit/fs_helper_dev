namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Blade8264_Fault_Port")]
    public partial class MT_System_NetworkManagement_Blade8264_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Blade8264FaultIndex_0C80186A_5939_3604_52F2_1A652AD2D5A2 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
