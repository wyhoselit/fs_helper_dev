namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$NetScreen_NSRP_Active_Fault_Interface")]
    public partial class MT_System_NetworkManagement_NetScreen_NSRP_Active_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string NetScreenNSRPActiveFaultIndex_BD1E5CC8_924B_0A81_C940_0588E6152CA5 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
