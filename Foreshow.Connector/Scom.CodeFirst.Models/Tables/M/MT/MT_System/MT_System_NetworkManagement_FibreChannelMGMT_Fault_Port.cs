namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$FibreChannelMGMT_Fault_Port")]
    public partial class MT_System_NetworkManagement_FibreChannelMGMT_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string FibreChannelMGMTFaultIndex_8476E762_A790_33F4_F6DE_9189DEF2774E { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
