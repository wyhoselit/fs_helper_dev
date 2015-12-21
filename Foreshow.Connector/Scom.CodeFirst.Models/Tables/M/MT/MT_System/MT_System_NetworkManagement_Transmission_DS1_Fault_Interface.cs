namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Transmission_DS1_Fault_Interface")]
    public partial class MT_System_NetworkManagement_Transmission_DS1_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string TransmissionDS1FaultIndex_447A6A6A_A0FC_A869_0F10_312BF07892E4 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
