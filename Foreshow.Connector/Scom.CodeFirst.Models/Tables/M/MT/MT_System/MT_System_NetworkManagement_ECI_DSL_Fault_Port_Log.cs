namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$ECI_DSL_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_ECI_DSL_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_ECIDSLFaultIndex_CB7E3B65_5835_40B8_E38D_E8B5C2A5ABE2 { get; set; }

        [StringLength(256)]
        public string Post_ECIDSLFaultIndex_CB7E3B65_5835_40B8_E38D_E8B5C2A5ABE2 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
