namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Adtran_Fault_Port")]
    public partial class MT_System_NetworkManagement_Adtran_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string AdtranFaultIndex_B79B5938_6B8C_825F_172B_F06C87F49F19 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
