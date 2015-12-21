namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$CiscoGSR_Fault_Interface")]
    public partial class MT_System_NetworkManagement_CiscoGSR_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string CiscoGSRFaultIndex_D8994FF7_314F_22FF_0DA3_36603A66AB3A { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
