namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Adtran_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_Adtran_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_AdtranFaultIndex_B79B5938_6B8C_825F_172B_F06C87F49F19 { get; set; }

        [StringLength(256)]
        public string Post_AdtranFaultIndex_B79B5938_6B8C_825F_172B_F06C87F49F19 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
