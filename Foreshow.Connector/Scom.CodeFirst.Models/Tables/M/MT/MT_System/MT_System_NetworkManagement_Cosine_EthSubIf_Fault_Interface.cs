namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Cosine_EthSubIf_Fault_Interface")]
    public partial class MT_System_NetworkManagement_Cosine_EthSubIf_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string CosineEthSubIfFaultIndex_18A8E1E3_80F6_1171_3AD5_B6DA18A69250 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
