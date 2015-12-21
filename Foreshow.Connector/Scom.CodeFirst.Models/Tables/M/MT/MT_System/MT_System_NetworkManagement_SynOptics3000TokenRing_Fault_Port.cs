namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$SynOptics3000TokenRing_Fault_Port")]
    public partial class MT_System_NetworkManagement_SynOptics3000TokenRing_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string SynOptics3000TokenRingFaultIndex_F6F7F4D0_C184_DFD5_8D7E_2FDC96A04B73 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
