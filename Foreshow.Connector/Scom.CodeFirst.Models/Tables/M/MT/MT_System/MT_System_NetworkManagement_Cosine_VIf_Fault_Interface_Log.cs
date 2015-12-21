namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Cosine_VIf_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_Cosine_VIf_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_CosineVIfFaultIndex_DC345906_D5C2_8217_89D8_9F138B1018F3 { get; set; }

        [StringLength(256)]
        public string Post_CosineVIfFaultIndex_DC345906_D5C2_8217_89D8_9F138B1018F3 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
