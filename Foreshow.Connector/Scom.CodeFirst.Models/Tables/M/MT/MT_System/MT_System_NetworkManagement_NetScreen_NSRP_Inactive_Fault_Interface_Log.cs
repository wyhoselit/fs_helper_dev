namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$NetScreen_NSRP_Inactive_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_NetScreen_NSRP_Inactive_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_NetScreenNSRPInactiveFaultIndex_267C0E8C_76BA_1FDB_54E4_633720CB12FB { get; set; }

        [StringLength(256)]
        public string Post_NetScreenNSRPInactiveFaultIndex_267C0E8C_76BA_1FDB_54E4_633720CB12FB { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
