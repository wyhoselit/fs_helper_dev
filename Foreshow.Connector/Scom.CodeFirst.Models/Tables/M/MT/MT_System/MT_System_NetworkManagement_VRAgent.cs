namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$VRAgent")]
    public partial class MT_System_NetworkManagement_VRAgent
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string RouterID_BF6BCB26_F09B_EB30_807A_020C8ABA3531 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
