namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$ECI_NI_Fault_Port")]
    public partial class MT_System_NetworkManagement_ECI_NI_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string ECINIFaultIndex_9E3D0BA8_DB13_132C_A150_EBA1B94FE196 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
