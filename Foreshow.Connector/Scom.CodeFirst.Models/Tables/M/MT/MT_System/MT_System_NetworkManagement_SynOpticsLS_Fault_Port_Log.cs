namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$SynOpticsLS_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_SynOpticsLS_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_SynOpticsLSFaultIndex_9181D7B5_1E9A_7AC4_6C45_4240CB9A7B3A { get; set; }

        [StringLength(256)]
        public string Post_SynOpticsLSFaultIndex_9181D7B5_1E9A_7AC4_6C45_4240CB9A7B3A { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
