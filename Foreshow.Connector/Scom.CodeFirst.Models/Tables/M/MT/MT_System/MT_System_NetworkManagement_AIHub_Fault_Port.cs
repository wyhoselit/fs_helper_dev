namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$AIHub_Fault_Port")]
    public partial class MT_System_NetworkManagement_AIHub_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string AIHubFaultIndex_A356990D_7B47_A2F2_11FD_D78EF6D4301B { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
