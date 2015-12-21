namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AlertSubscriptionState")]
    public partial class AlertSubscriptionState
    {
        [Key]
        [Column(Order = 0)]
        public Guid RuleId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid TargetBaseManagedEntityId { get; set; }

        public DateTime State { get; set; }

        public DateTime LastModified { get; set; }

        public virtual Rule Rule { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
