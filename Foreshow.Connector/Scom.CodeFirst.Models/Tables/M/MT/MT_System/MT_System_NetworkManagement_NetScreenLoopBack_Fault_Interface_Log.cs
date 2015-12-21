namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$NetScreenLoopBack_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_NetScreenLoopBack_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_NetScreenLoopBackFaultIndex_54FBE581_C7E7_ADC7_9A7B_09D670F323CA { get; set; }

        [StringLength(256)]
        public string Post_NetScreenLoopBackFaultIndex_54FBE581_C7E7_ADC7_9A7B_09D670F323CA { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
