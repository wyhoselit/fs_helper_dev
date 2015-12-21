namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Blade8264_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_Blade8264_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_Blade8264FaultIndex_0C80186A_5939_3604_52F2_1A652AD2D5A2 { get; set; }

        [StringLength(256)]
        public string Post_Blade8264FaultIndex_0C80186A_5939_3604_52F2_1A652AD2D5A2 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
