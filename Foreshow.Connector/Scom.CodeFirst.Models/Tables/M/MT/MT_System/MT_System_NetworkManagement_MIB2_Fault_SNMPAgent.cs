namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$MIB2_Fault_SNMPAgent")]
    public partial class MT_System_NetworkManagement_MIB2_Fault_SNMPAgent
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Index_CDA043DC_BCBD_A179_9D3B_AB51129B9448 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
