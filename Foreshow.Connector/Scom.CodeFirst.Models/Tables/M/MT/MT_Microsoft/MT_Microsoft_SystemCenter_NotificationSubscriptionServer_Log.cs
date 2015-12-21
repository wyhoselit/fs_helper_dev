namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$NotificationSubscriptionServer_Log")]
    public partial class MT_Microsoft_SystemCenter_NotificationSubscriptionServer_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_WebConsoleUrl_CECFB65A_CE53_58D3_71E1_522BEE942100 { get; set; }

        [StringLength(256)]
        public string Post_WebConsoleUrl_CECFB65A_CE53_58D3_71E1_522BEE942100 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
