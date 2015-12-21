namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MT_GroomingConfiguration
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public int RetentionPeriodInMinutes { get; set; }

        [Required]
        [StringLength(256)]
        public string StoredProcedure { get; set; }

        public string Criteria { get; set; }

        public bool IsInternal { get; set; }

        public Guid TargetId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public int BatchSize { get; set; }

        public Guid Category { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
