namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$TopspinInterfaceIB_Fault_Interface")]
    public partial class MT_System_NetworkManagement_TopspinInterfaceIB_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string TopspinInterfaceIBFaultIndex_AFB3F812_ECAC_E1A5_B40B_71DCC3FCC23E { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
