namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMGUEST$FT")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMGUEST_FT
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string hostSecondary_8FB8A3EC_18AA_A9CC_2854_B47CEF2AA2F3 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
