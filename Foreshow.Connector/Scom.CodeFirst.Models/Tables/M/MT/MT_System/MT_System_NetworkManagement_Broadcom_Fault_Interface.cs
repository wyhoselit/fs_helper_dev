namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Broadcom_Fault_Interface")]
    public partial class MT_System_NetworkManagement_Broadcom_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string BroadcomFaultIndex_561EEA6B_D82B_26D3_6342_3DA549004B6F { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
