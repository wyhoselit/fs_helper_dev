namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("JobStatusView")]
    public partial class JobStatusView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid TaskId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid BatchId { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string SubmittedBy { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(256)]
        public string RunningAs { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid TargetObjectId { get; set; }

        [Key]
        [Column(Order = 6)]
        public Guid TargetClassId { get; set; }

        [Key]
        [Column(Order = 7)]
        public Guid LocationId { get; set; }

        [Key]
        [Column(Order = 8)]
        public byte Status { get; set; }

        public DateTime? StatusLastModified { get; set; }

        public string Output { get; set; }

        public int? ErrorCode { get; set; }

        [StringLength(2048)]
        public string ErrorMessage { get; set; }

        [Key]
        [Column(Order = 9)]
        public DateTime TimeScheduled { get; set; }

        public DateTime? TimeStarted { get; set; }

        public DateTime? TimeFinished { get; set; }

        public byte? ProgressValue { get; set; }

        [StringLength(256)]
        public string ProgressMessage { get; set; }

        public string ProgressData { get; set; }

        public DateTime? ProgressLastModified { get; set; }

        [Key]
        [Column(Order = 10)]
        public DateTime LastModified { get; set; }

        [Key]
        [Column(Order = 11, TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] LastModifiedTimestamp { get; set; }
    }
}
