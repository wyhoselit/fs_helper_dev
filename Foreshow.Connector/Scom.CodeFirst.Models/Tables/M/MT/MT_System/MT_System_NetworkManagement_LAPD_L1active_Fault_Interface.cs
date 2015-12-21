namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$LAPD_L1active_Fault_Interface")]
    public partial class MT_System_NetworkManagement_LAPD_L1active_Fault_Interface
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string LAPDL1activeFaultIndex_35FAFCC6_C7FB_691B_B015_ED2020ACD541 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
