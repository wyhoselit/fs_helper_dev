namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$WellfleetRouter_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_WellfleetRouter_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_WellfleetRouterFaultIndex_2BAF41F4_5BC7_9870_7144_CEB7B4411B24 { get; set; }

        [StringLength(256)]
        public string Post_WellfleetRouterFaultIndex_2BAF41F4_5BC7_9870_7144_CEB7B4411B24 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
