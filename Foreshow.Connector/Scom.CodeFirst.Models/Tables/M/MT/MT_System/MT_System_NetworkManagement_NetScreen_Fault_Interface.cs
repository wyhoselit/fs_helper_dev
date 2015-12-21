namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$NetScreen_Fault_Interface")]
    public partial class MT_System_NetworkManagement_NetScreen_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string NetScreenFaultIndex_6920C35C_A6AC_E189_14B6_0E078ACE50E4 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
