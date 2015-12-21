namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$AlcatelOmni_Card_Redundancy_Fault_Card_Log")]
    public partial class MT_System_NetworkManagement_AlcatelOmni_Card_Redundancy_Fault_Card_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
