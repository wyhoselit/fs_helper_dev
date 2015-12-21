namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$CiscoGSR_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_CiscoGSR_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_CiscoGSRFaultIndex_D8994FF7_314F_22FF_0DA3_36603A66AB3A { get; set; }

        [StringLength(256)]
        public string Post_CiscoGSRFaultIndex_D8994FF7_314F_22FF_0DA3_36603A66AB3A { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
