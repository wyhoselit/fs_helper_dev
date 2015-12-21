namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$NotificationSubscriptionServer")]
    public partial class MT_Microsoft_SystemCenter_NotificationSubscriptionServer
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string WebConsoleUrl_CECFB65A_CE53_58D3_71E1_522BEE942100 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
