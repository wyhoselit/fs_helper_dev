namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$DLCI_MIB2_Fault_Interface")]
    public partial class MT_System_NetworkManagement_DLCI_MIB2_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string DLCIMIB2FaultIndex_1B7EBDE7_6CCD_33DA_DAA9_425A2AA693B5 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
