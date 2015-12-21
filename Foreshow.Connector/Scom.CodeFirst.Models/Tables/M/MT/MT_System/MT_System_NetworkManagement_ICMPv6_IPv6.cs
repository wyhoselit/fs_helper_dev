namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$ICMPv6_IPv6")]
    public partial class MT_System_NetworkManagement_ICMPv6_IPv6
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Index_504A190E_0617_1277_B1EC_59BBA84E6855 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
