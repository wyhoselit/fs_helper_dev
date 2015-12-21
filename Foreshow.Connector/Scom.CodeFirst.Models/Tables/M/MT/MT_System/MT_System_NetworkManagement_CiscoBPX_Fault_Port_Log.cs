namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$CiscoBPX_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_CiscoBPX_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_CiscoBPXFaultIndex_02167180_623A_98FD_DCBD_40463FB5DFF3 { get; set; }

        [StringLength(256)]
        public string Post_CiscoBPXFaultIndex_02167180_623A_98FD_DCBD_40463FB5DFF3 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
