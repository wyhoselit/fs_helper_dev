namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$LAPD_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_LAPD_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_LAPDFaultIndex_D36EE243_0F07_BABC_FFA9_7E242CFE00BF { get; set; }

        [StringLength(256)]
        public string Post_LAPDFaultIndex_D36EE243_0F07_BABC_FFA9_7E242CFE00BF { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
