namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Cisco_GrandJunctionEnvMon_Redundant_Fault_PowerSupply")]
    public partial class MT_System_NetworkManagement_Cisco_GrandJunctionEnvMon_Redundant_Fault_PowerSupply
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
