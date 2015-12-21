namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$HuaweiMA56XX_Fault_Port")]
    public partial class MT_System_NetworkManagement_HuaweiMA56XX_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string HuaweiMA56XXFaultIndex_B6E80670_C2F5_9EB6_2039_2189CD97C9A9 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
