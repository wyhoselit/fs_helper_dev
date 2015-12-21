namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Juniper_MPLS_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_Juniper_MPLS_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_JuniperMPLSFaultIndex_58B8C276_CDA7_B5DF_C690_1335EF198266 { get; set; }

        [StringLength(256)]
        public string Post_JuniperMPLSFaultIndex_58B8C276_CDA7_B5DF_C690_1335EF198266 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
