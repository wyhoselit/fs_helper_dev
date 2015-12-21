namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$DuplicateIPv6_Log")]
    public partial class MT_System_NetworkManagement_DuplicateIPv6_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_DuplicatedBySystems_D55BDA86_BE3B_408E_567A_D30A0E33CC32 { get; set; }

        [StringLength(256)]
        public string Post_DuplicatedBySystems_D55BDA86_BE3B_408E_567A_D30A0E33CC32 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
