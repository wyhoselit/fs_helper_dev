namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$SynOptics3000_Fault_Port")]
    public partial class MT_System_NetworkManagement_SynOptics3000_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string SynOptics3000FaultIndex_E0C09920_C9A4_86D0_16A1_9E685471495B { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
