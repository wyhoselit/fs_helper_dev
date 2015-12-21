namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$CiscoSRP_Sub_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_CiscoSRP_Sub_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_CiscoSRPFaultIndex_FAECD122_D2FB_3F6D_151A_CAD2CC5679B2 { get; set; }

        [StringLength(256)]
        public string Post_CiscoSRPFaultIndex_FAECD122_D2FB_3F6D_151A_CAD2CC5679B2 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
