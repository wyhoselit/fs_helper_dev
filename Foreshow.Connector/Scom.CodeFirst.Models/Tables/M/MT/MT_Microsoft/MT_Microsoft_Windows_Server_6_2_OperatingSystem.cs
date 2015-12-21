namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Server$6$2$OperatingSystem")]
    public partial class MT_Microsoft_Windows_Server_6_2_OperatingSystem
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string InstallType_EE64CB8B_1914_5627_2380_654E72500527 { get; set; }

        [StringLength(256)]
        public string PowerPlan_82E33F45_FA95_AE81_9A18_DFEC03F016EE { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
