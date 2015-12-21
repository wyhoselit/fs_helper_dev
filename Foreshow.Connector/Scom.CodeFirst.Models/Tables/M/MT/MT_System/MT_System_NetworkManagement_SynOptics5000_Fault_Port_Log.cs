namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$SynOptics5000_Fault_Port_Log")]
    public partial class MT_System_NetworkManagement_SynOptics5000_Fault_Port_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_SynOptics5000FaultIndex_0706E24C_DD4B_9994_0125_8AD94E721F22 { get; set; }

        [StringLength(256)]
        public string Post_SynOptics5000FaultIndex_0706E24C_DD4B_9994_0125_8AD94E721F22 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
