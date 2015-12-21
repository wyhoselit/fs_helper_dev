namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$MIB2_Fault_SNMPAgent_Log")]
    public partial class MT_System_NetworkManagement_MIB2_Fault_SNMPAgent_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_Index_CDA043DC_BCBD_A179_9D3B_AB51129B9448 { get; set; }

        [StringLength(256)]
        public string Post_Index_CDA043DC_BCBD_A179_9D3B_AB51129B9448 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
