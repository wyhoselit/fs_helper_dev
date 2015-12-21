namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DiagnosticJobStatusView")]
    public partial class DiagnosticJobStatusView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        public Guid? DiagnosticId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid StateChangeEventId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid TargetObjectId { get; set; }

        [StringLength(256)]
        public string SubmittedBy { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte Status { get; set; }

        public string Output { get; set; }

        public int? ErrorCode { get; set; }

        public string ErrorMessage { get; set; }

        public DateTime? TimeScheduled { get; set; }

        public DateTime? TimeStarted { get; set; }

        public DateTime? TimeFinished { get; set; }

        [Key]
        [Column(Order = 4)]
        public DateTime LastModified { get; set; }

        [Key]
        [Column(Order = 5, TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] LastModifiedTimestamp { get; set; }
    }
}
