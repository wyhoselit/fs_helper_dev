namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$NetScreen_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_NetScreen_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_NetScreenFaultIndex_6920C35C_A6AC_E189_14B6_0E078ACE50E4 { get; set; }

        [StringLength(256)]
        public string Post_NetScreenFaultIndex_6920C35C_A6AC_E189_14B6_0E078ACE50E4 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
