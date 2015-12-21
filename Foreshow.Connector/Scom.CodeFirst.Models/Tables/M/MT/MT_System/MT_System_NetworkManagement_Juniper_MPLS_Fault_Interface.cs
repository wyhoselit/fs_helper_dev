namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Juniper_MPLS_Fault_Interface")]
    public partial class MT_System_NetworkManagement_Juniper_MPLS_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string JuniperMPLSFaultIndex_58B8C276_CDA7_B5DF_C690_1335EF198266 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
