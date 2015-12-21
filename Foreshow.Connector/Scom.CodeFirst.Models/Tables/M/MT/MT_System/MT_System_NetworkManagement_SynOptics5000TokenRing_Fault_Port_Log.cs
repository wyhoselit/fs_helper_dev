namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$SynOptics5000TokenRing_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_SynOptics5000TokenRing_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_SynOptics5000TokenRingFaultIndex_BC1527BD_1468_37E0_2661_C31BC5255591 { get; set; }

        [StringLength(256)]
        public string Post_SynOptics5000TokenRingFaultIndex_BC1527BD_1468_37E0_2661_C31BC5255591 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
