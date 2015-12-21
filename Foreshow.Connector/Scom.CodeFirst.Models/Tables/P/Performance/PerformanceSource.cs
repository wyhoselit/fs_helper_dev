namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PerformanceSource")]
    public partial class PerformanceSource
    {
        public Guid PerformanceSourceId { get; set; }

        [Key]
        public int PerformanceSourceInternalId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid PerformanceCounterId { get; set; }

        public Guid RuleId { get; set; }

        [StringLength(255)]
        public string PerfmonInstanceName { get; set; }

        public double? LastSampledValue { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }

        public virtual PerformanceCounter PerformanceCounter { get; set; }

        public virtual Rule Rule { get; set; }
    }
}
