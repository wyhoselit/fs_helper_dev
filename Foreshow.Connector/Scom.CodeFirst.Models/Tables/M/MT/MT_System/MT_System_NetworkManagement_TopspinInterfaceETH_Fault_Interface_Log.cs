namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$TopspinInterfaceETH_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_TopspinInterfaceETH_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_TopspinInterfaceETHFaultIndex_2979E159_7883_4A88_45B2_592AF4621D83 { get; set; }

        [StringLength(256)]
        public string Post_TopspinInterfaceETHFaultIndex_2979E159_7883_4A88_45B2_592AF4621D83 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
