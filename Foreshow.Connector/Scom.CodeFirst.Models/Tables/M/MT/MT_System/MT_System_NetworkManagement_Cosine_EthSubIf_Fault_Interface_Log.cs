namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Cosine_EthSubIf_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_Cosine_EthSubIf_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_CosineEthSubIfFaultIndex_18A8E1E3_80F6_1171_3AD5_B6DA18A69250 { get; set; }

        [StringLength(256)]
        public string Post_CosineEthSubIfFaultIndex_18A8E1E3_80F6_1171_3AD5_B6DA18A69250 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
