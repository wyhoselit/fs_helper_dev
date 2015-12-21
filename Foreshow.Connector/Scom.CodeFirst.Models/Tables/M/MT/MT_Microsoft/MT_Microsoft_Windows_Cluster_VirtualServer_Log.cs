namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Cluster$VirtualServer_Log")]
    public partial class MT_Microsoft_Windows_Cluster_VirtualServer_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public bool? Pre_ProxyingEnabled_9C238728_9341_7F77_8AF9_C9218C44069A { get; set; }

        public bool? Post_ProxyingEnabled_9C238728_9341_7F77_8AF9_C9218C44069A { get; set; }

        [StringLength(256)]
        public string Pre_Network_2ED127B6_6D37_1B0D_1BFE_372E8684E73A { get; set; }

        [StringLength(256)]
        public string Post_Network_2ED127B6_6D37_1B0D_1BFE_372E8684E73A { get; set; }

        [StringLength(256)]
        public string Pre_SubnetMask_D9D0A1A5_BCBF_33B5_37CE_A0825F51FF88 { get; set; }

        [StringLength(256)]
        public string Post_SubnetMask_D9D0A1A5_BCBF_33B5_37CE_A0825F51FF88 { get; set; }

        [StringLength(256)]
        public string Pre_GroupName_88434F40_1728_D52D_B5CC_3CDF3776BC3F { get; set; }

        [StringLength(256)]
        public string Post_GroupName_88434F40_1728_D52D_B5CC_3CDF3776BC3F { get; set; }

        public bool? Pre_EnableNetBIOS_6A92EC29_89D6_4519_1444_A3BC303EFB8C { get; set; }

        public bool? Post_EnableNetBIOS_6A92EC29_89D6_4519_1444_A3BC303EFB8C { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
