namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$SynOptics3000_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_SynOptics3000_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_SynOptics3000FaultIndex_E0C09920_C9A4_86D0_16A1_9E685471495B { get; set; }

        [StringLength(256)]
        public string Post_SynOptics3000FaultIndex_E0C09920_C9A4_86D0_16A1_9E685471495B { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
