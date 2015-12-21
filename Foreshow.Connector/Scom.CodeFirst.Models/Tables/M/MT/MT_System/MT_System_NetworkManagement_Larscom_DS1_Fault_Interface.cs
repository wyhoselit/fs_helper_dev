namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Larscom_DS1_Fault_Interface")]
    public partial class MT_System_NetworkManagement_Larscom_DS1_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string LarscomDS1FaultIndex_53802CC4_2461_74EC_474C_B965417D2CD1 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
