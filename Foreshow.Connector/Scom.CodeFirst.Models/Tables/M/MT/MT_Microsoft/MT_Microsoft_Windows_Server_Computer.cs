namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Server$Computer")]
    public partial class MT_Microsoft_Windows_Server_Computer
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public bool? IsVirtualNode_B880813A_A3C6_D422_463E_E5739F81BDCA { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
