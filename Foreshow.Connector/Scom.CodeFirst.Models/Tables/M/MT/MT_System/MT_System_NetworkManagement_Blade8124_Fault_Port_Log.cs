namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Blade8124_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_Blade8124_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_Blade8124FaultIndex_9FE7FAD3_7A89_7D20_4C39_FEC06CAA29E1 { get; set; }

        [StringLength(256)]
        public string Post_Blade8124FaultIndex_9FE7FAD3_7A89_7D20_4C39_FEC06CAA29E1 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
