namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$CiscoSRP_Sub_Fault_Interface")]
    public partial class MT_System_NetworkManagement_CiscoSRP_Sub_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string CiscoSRPFaultIndex_FAECD122_D2FB_3F6D_151A_CAD2CC5679B2 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
