namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$iDRAC7Monolithic$NetworkDevice")]
    public partial class MT_Dell_iDRAC7Monolithic_NetworkDevice
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
