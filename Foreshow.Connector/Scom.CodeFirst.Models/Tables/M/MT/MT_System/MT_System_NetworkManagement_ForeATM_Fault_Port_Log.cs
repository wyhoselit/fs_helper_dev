namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$ForeATM_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_ForeATM_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_ForeATMFaultIndex_F49BA76F_8B49_F717_08C7_22A2A4569E42 { get; set; }

        [StringLength(256)]
        public string Post_ForeATMFaultIndex_F49BA76F_8B49_F717_08C7_22A2A4569E42 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
