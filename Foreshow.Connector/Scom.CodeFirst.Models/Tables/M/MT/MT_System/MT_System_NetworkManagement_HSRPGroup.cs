namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$HSRPGroup")]
    public partial class MT_System_NetworkManagement_HSRPGroup
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string VirtualIP_605B82B4_1019_E539_EBE2_3ACA0E7F9DFB { get; set; }

        public int? GroupNumber_762E1D2C_61D0_624D_60D9_44DF0B221C32 { get; set; }

        [StringLength(256)]
        public string VirtualMAC_0E94FC63_736C_A00D_1AD6_25896AA3E59F { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
