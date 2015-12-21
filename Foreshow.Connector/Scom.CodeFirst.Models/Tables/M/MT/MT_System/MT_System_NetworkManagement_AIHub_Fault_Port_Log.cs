namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$AIHub_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_AIHub_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_AIHubFaultIndex_A356990D_7B47_A2F2_11FD_D78EF6D4301B { get; set; }

        [StringLength(256)]
        public string Post_AIHubFaultIndex_A356990D_7B47_A2F2_11FD_D78EF6D4301B { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
