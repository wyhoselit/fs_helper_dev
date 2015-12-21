namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("JobConfigurationView")]
    public partial class JobConfigurationView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid BatchId { get; set; }

        public byte[] InputConfiguration { get; set; }

        public long? TaskTimeoutTicks { get; set; }

        public bool? TaskTracingFlag { get; set; }

        public bool? CanCancel { get; set; }

        public bool? CanSuspend { get; set; }

        [Key]
        [Column(Order = 2)]
        public string TargetDisplayName { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string TaskName { get; set; }
    }
}
