namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$MIB2Common_Fault_NetworkAdapter")]
    public partial class MT_System_NetworkManagement_MIB2Common_Fault_NetworkAdapter
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string MIB2CommonFaultIndex_3252C1D3_AAC4_8EAC_58FF_85888A2133AA { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
