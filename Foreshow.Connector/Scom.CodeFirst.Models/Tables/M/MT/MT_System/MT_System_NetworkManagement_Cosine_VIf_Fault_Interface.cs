namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Cosine_VIf_Fault_Interface")]
    public partial class MT_System_NetworkManagement_Cosine_VIf_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string CosineVIfFaultIndex_DC345906_D5C2_8217_89D8_9F138B1018F3 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
