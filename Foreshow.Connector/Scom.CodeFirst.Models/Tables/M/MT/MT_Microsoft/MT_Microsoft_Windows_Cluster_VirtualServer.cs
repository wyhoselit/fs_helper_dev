namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Cluster$VirtualServer")]
    public partial class MT_Microsoft_Windows_Cluster_VirtualServer
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public bool? ProxyingEnabled_9C238728_9341_7F77_8AF9_C9218C44069A { get; set; }

        [StringLength(256)]
        public string Network_2ED127B6_6D37_1B0D_1BFE_372E8684E73A { get; set; }

        [StringLength(256)]
        public string SubnetMask_D9D0A1A5_BCBF_33B5_37CE_A0825F51FF88 { get; set; }

        [StringLength(256)]
        public string GroupName_88434F40_1728_D52D_B5CC_3CDF3776BC3F { get; set; }

        public bool? EnableNetBIOS_6A92EC29_89D6_4519_1444_A3BC303EFB8C { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
