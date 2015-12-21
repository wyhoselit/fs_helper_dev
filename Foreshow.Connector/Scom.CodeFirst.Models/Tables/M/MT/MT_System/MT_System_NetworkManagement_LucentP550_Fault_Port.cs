namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$LucentP550_Fault_Port")]
    public partial class MT_System_NetworkManagement_LucentP550_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string LucentP550FaultIndex_F0C8F712_A9B5_4986_55A6_1A7473FAA06B { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
