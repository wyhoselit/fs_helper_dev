namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$ECI_DSL_Fault_Port")]
    public partial class MT_System_NetworkManagement_ECI_DSL_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string ECIDSLFaultIndex_CB7E3B65_5835_40B8_E38D_E8B5C2A5ABE2 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
