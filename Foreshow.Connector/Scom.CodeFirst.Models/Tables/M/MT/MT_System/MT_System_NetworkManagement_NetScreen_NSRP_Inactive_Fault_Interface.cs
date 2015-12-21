namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$NetScreen_NSRP_Inactive_Fault_Interface")]
    public partial class MT_System_NetworkManagement_NetScreen_NSRP_Inactive_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string NetScreenNSRPInactiveFaultIndex_267C0E8C_76BA_1FDB_54E4_633720CB12FB { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
