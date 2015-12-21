namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$SynOpticsLS_Fault_Port")]
    public partial class MT_System_NetworkManagement_SynOpticsLS_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string SynOpticsLSFaultIndex_9181D7B5_1E9A_7AC4_6C45_4240CB9A7B3A { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
