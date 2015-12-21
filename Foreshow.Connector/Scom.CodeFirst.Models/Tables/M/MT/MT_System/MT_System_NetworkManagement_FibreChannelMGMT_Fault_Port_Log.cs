namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$FibreChannelMGMT_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_FibreChannelMGMT_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_FibreChannelMGMTFaultIndex_8476E762_A790_33F4_F6DE_9189DEF2774E { get; set; }

        [StringLength(256)]
        public string Post_FibreChannelMGMTFaultIndex_8476E762_A790_33F4_F6DE_9189DEF2774E { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
