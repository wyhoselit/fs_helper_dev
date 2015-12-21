namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$PendingNetworkDevice")]
    public partial class MT_System_NetworkManagement_PendingNetworkDevice
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Status_E22DB410_02C9_9D50_86D3_FE6B9293BB83 { get; set; }

        [Required]
        [StringLength(256)]
        public string SystemName_0E1990B8_3654_4671_CE81_B1FC4646EE75 { get; set; }

        [StringLength(256)]
        public string Reason_C16B8560_1296_B7CF_9A6E_F25F85C214B9 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
