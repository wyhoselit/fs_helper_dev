namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Transmission_DS3_Fault_Interface")]
    public partial class MT_System_NetworkManagement_Transmission_DS3_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string TransmissionDS3FaultIndex_77706098_C484_E2AF_0688_71AE8076E52F { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
