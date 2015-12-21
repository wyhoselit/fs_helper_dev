namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$MIB2_ifMIB_CiscoRouterEthernet_Performance_Interface")]
    public partial class MT_System_NetworkManagement_MIB2_ifMIB_CiscoRouterEthernet_Performance_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
