namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$SubscriptionWorkflowTarget")]
    public partial class MTV_Microsoft_SystemCenter_SubscriptionWorkflowTarget
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [Key]
        [Column(Order = 1)]
        public string DisplayName { get; set; }
    }
}
