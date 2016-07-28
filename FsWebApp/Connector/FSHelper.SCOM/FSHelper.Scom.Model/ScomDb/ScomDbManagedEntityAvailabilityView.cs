using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FSHelper.Scom.Model
{
    [Table("ManagedEntityAvailabilityView")]
    public class ScomDbManagedEntityAvailabilityView
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public bool? IsAvailable { get; set; }
        public DateTime? AvailabilityLastModified { get; set; }
    }
}