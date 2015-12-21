namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$WellfleetRouter_Fault_Interface")]
    public partial class MT_System_NetworkManagement_WellfleetRouter_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string WellfleetRouterFaultIndex_2BAF41F4_5BC7_9870_7144_CEB7B4411B24 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
