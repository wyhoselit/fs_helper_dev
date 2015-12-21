namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$DuplicateIPv6")]
    public partial class MT_System_NetworkManagement_DuplicateIPv6
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string DuplicatedBySystems_D55BDA86_BE3B_408E_567A_D30A0E33CC32 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
