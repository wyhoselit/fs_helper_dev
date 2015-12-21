namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$NetScreen_NSRP_Active_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_NetScreen_NSRP_Active_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_NetScreenNSRPActiveFaultIndex_BD1E5CC8_924B_0A81_C940_0588E6152CA5 { get; set; }

        [StringLength(256)]
        public string Post_NetScreenNSRPActiveFaultIndex_BD1E5CC8_924B_0A81_C940_0588E6152CA5 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
