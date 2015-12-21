namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$HuaweiMA56XX_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_HuaweiMA56XX_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_HuaweiMA56XXFaultIndex_B6E80670_C2F5_9EB6_2039_2189CD97C9A9 { get; set; }

        [StringLength(256)]
        public string Post_HuaweiMA56XXFaultIndex_B6E80670_C2F5_9EB6_2039_2189CD97C9A9 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
