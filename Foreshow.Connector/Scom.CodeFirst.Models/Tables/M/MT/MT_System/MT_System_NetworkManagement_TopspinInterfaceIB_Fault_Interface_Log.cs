namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$TopspinInterfaceIB_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_TopspinInterfaceIB_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_TopspinInterfaceIBFaultIndex_AFB3F812_ECAC_E1A5_B40B_71DCC3FCC23E { get; set; }

        [StringLength(256)]
        public string Post_TopspinInterfaceIBFaultIndex_AFB3F812_ECAC_E1A5_B40B_71DCC3FCC23E { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
