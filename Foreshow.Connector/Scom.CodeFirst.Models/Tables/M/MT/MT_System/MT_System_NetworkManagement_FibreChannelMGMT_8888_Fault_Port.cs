namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$FibreChannelMGMT_8888_Fault_Port")]
    public partial class MT_System_NetworkManagement_FibreChannelMGMT_8888_Fault_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string FibreChannelMGMT8888FaultIndex_50C744A1_3EF2_5BBF_0A8C_FBC9FFB0F3A0 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
