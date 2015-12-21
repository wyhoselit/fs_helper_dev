namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Availability")]
    public partial class Availability
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public bool IsAvailable { get; set; }

        public byte? ReasonCode { get; set; }

        public DateTime LastModified { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
