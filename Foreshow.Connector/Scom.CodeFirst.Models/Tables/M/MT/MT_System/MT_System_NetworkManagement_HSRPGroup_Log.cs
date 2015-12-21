namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$HSRPGroup_Log")]
    public partial class MT_System_NetworkManagement_HSRPGroup_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_VirtualIP_605B82B4_1019_E539_EBE2_3ACA0E7F9DFB { get; set; }

        [StringLength(256)]
        public string Post_VirtualIP_605B82B4_1019_E539_EBE2_3ACA0E7F9DFB { get; set; }

        public int? Pre_GroupNumber_762E1D2C_61D0_624D_60D9_44DF0B221C32 { get; set; }

        public int? Post_GroupNumber_762E1D2C_61D0_624D_60D9_44DF0B221C32 { get; set; }

        [StringLength(256)]
        public string Pre_VirtualMAC_0E94FC63_736C_A00D_1AD6_25896AA3E59F { get; set; }

        [StringLength(256)]
        public string Post_VirtualMAC_0E94FC63_736C_A00D_1AD6_25896AA3E59F { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
