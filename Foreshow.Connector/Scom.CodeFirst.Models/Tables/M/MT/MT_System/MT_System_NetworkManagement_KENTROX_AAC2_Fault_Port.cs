namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$KENTROX_AAC2_Fault_Port")]
    public partial class MT_System_NetworkManagement_KENTROX_AAC2_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string KENTROXFaultIndex_6B22AF57_0D9D_8E86_E76B_EE30A58DC6F5 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
