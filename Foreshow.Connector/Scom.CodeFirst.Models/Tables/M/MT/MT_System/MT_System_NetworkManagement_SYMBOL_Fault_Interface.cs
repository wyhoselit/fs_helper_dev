namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$SYMBOL_Fault_Interface")]
    public partial class MT_System_NetworkManagement_SYMBOL_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string SYMBOLFaultIndex_C37774CA_F8A3_CD41_AA42_5A1DF75E2758 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
