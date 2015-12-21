namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Blade8124_Fault_Port")]
    public partial class MT_System_NetworkManagement_Blade8124_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Blade8124FaultIndex_9FE7FAD3_7A89_7D20_4C39_FEC06CAA29E1 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
