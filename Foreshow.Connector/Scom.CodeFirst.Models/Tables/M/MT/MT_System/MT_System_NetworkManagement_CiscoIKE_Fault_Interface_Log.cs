namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$CiscoIKE_Fault_Interface_Log")]
    public partial class MT_System_NetworkManagement_CiscoIKE_Fault_Interface_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_CiscoIKEFaultIndex_F177E1DE_B713_131D_E538_D3B5D7183D6C { get; set; }

        [StringLength(256)]
        public string Post_CiscoIKEFaultIndex_F177E1DE_B713_131D_E538_D3B5D7183D6C { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
