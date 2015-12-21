namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$CiscoBPX_Fault_Port")]
    public partial class MT_System_NetworkManagement_CiscoBPX_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string CiscoBPXFaultIndex_02167180_623A_98FD_DCBD_40463FB5DFF3 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
