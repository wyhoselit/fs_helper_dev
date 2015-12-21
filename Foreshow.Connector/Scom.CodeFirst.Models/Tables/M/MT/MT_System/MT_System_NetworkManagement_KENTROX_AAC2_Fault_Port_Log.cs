namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$KENTROX_AAC2_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_KENTROX_AAC2_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_KENTROXFaultIndex_6B22AF57_0D9D_8E86_E76B_EE30A58DC6F5 { get; set; }

        [StringLength(256)]
        public string Post_KENTROXFaultIndex_6B22AF57_0D9D_8E86_E76B_EE30A58DC6F5 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
