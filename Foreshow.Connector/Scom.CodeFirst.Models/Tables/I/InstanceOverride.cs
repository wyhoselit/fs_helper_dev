namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("InstanceOverride")]
    public partial class InstanceOverride
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? OverrideableParameterId { get; set; }

        public Guid? RuleId { get; set; }

        public Guid? MonitorId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Value { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }

        public virtual Monitor Monitor { get; set; }

        public virtual Rule Rule { get; set; }
    }
}
