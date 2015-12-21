namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Larscom_DS3_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_Larscom_DS3_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_LarscomDS3FaultIndex_1BC3D41E_E00F_2009_7E31_8FF22991D776 { get; set; }

        [StringLength(256)]
        public string Post_LarscomDS3FaultIndex_1BC3D41E_E00F_2009_7E31_8FF22991D776 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
