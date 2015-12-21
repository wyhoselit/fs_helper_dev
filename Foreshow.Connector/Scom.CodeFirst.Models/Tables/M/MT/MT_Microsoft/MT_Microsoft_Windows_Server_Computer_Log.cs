namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Server$Computer_Log")]
    public partial class MT_Microsoft_Windows_Server_Computer_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public bool? Pre_IsVirtualNode_B880813A_A3C6_D422_463E_E5739F81BDCA { get; set; }

        public bool? Post_IsVirtualNode_B880813A_A3C6_D422_463E_E5739F81BDCA { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
