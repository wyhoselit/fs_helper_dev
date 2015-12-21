namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MonitoringJobStatu
    {
        [Key]
        public Guid JobId { get; set; }

        public Guid? DiagnosticId { get; set; }

        public Guid? RecoveryId { get; set; }

        public Guid StateChangeEventId { get; set; }

        [StringLength(256)]
        public string SubmittedBy { get; set; }

        public byte Status { get; set; }

        public string Output { get; set; }

        public int? ErrorCode { get; set; }

        public string ErrorMessage { get; set; }

        public DateTime? TimeScheduled { get; set; }

        public DateTime? TimeStarted { get; set; }

        public DateTime? TimeFinished { get; set; }

        public DateTime LastModified { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] LastModifiedTimestamp { get; set; }

        public virtual Diagnostic Diagnostic { get; set; }

        public virtual Recovery Recovery { get; set; }

        public virtual StateChangeEvent StateChangeEvent { get; set; }
    }
}
