namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$LAPD_Fault_Interface")]
    public partial class MT_System_NetworkManagement_LAPD_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string LAPDFaultIndex_D36EE243_0F07_BABC_FFA9_7E242CFE00BF { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
