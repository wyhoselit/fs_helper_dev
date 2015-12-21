namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$SynOptics5000TokenRing_Fault_Port")]
    public partial class MT_System_NetworkManagement_SynOptics5000TokenRing_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string SynOptics5000TokenRingFaultIndex_BC1527BD_1468_37E0_2661_C31BC5255591 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
