namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Larscom_DS3_Fault_Interface")]
    public partial class MT_System_NetworkManagement_Larscom_DS3_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string LarscomDS3FaultIndex_1BC3D41E_E00F_2009_7E31_8FF22991D776 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
