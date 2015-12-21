namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Brocade_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_Brocade_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_BrocadeFaultIndex_6756A40C_DDA1_5B61_3475_353846A825EE { get; set; }

        [StringLength(256)]
        public string Post_BrocadeFaultIndex_6756A40C_DDA1_5B61_3475_353846A825EE { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
