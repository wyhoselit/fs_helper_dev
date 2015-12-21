namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$VRAgent_Log")]
    public partial class MT_System_NetworkManagement_VRAgent_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_RouterID_BF6BCB26_F09B_EB30_807A_020C8ABA3531 { get; set; }

        [StringLength(256)]
        public string Post_RouterID_BF6BCB26_F09B_EB30_807A_020C8ABA3531 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
