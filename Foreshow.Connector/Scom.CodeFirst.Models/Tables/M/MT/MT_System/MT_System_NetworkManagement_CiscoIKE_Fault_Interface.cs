namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$CiscoIKE_Fault_Interface")]
    public partial class MT_System_NetworkManagement_CiscoIKE_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string CiscoIKEFaultIndex_F177E1DE_B713_131D_E538_D3B5D7183D6C { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
