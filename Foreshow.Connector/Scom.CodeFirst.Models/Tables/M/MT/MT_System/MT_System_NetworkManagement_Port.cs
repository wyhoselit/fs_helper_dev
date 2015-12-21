namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Port")]
    public partial class MT_System_NetworkManagement_Port
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(38)]
        public string PortNumber_465D8CEE_772F_2E64_5A53_850171491673 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
