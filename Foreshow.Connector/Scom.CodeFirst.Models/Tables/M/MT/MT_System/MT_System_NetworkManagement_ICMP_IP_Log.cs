namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$ICMP_IP_Log")]
    public partial class MT_System_NetworkManagement_ICMP_IP_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_Index_A971B837_9C31_C8B6_ECEB_4E292B207AD8 { get; set; }

        [StringLength(256)]
        public string Post_Index_A971B837_9C31_C8B6_ECEB_4E292B207AD8 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
