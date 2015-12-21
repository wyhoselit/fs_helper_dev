namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ManagedEntityAvailabilityView")]
    public partial class ManagedEntityAvailabilityView
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public bool? IsAvailable { get; set; }

        public DateTime? AvailabilityLastModified { get; set; }
    }
}
