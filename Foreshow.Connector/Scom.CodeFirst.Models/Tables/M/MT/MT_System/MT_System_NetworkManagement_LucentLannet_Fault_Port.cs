namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$LucentLannet_Fault_Port")]
    public partial class MT_System_NetworkManagement_LucentLannet_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string LucentLannetFaultIndex_36DBAF19_DB91_3D58_120E_6CF5F7B15665 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
