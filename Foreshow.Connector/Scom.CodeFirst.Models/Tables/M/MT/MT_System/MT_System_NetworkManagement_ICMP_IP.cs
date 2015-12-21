namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$ICMP_IP")]
    public partial class MT_System_NetworkManagement_ICMP_IP
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Index_A971B837_9C31_C8B6_ECEB_4E292B207AD8 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
