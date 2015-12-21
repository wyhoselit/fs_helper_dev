namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("InstanceOverrideView")]
    public partial class InstanceOverrideView
    {
        [Key]
        [Column(Order = 0)]
        public Guid MonitoringObjectId { get; set; }

        public Guid? OverrideDefinitionId { get; set; }

        public Guid? MonitoringRuleId { get; set; }

        public Guid? MonitorId { get; set; }

        public Guid? TypeId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Value { get; set; }
    }
}
