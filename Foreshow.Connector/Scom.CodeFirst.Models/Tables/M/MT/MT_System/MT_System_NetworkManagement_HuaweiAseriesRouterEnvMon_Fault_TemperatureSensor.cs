namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$HuaweiAseriesRouterEnvMon_Fault_TemperatureSensor")]
    public partial class MT_System_NetworkManagement_HuaweiAseriesRouterEnvMon_Fault_TemperatureSensor
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
