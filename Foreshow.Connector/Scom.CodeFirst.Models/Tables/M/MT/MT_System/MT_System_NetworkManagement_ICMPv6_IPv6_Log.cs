namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$ICMPv6_IPv6_Log")]
    public partial class MT_System_NetworkManagement_ICMPv6_IPv6_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_Index_504A190E_0617_1277_B1EC_59BBA84E6855 { get; set; }

        [StringLength(256)]
        public string Post_Index_504A190E_0617_1277_B1EC_59BBA84E6855 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
