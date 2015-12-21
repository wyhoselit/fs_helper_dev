namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class JobStatu
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public JobStatu()
        {
            JobLogs = new HashSet<JobLog>();
        }

        public Guid JobId { get; set; }

        public Guid TaskId { get; set; }

        public Guid BatchId { get; set; }

        [Required]
        [StringLength(256)]
        public string SubmittedBy { get; set; }

        [Required]
        [StringLength(256)]
        public string RunningAs { get; set; }

        public Guid TargetEntityId { get; set; }

        public Guid LocationEntityId { get; set; }

        public byte Status { get; set; }

        public string Output { get; set; }

        public int? ErrorCode { get; set; }

        [StringLength(2048)]
        public string ErrorMessage { get; set; }

        public DateTime TimeScheduled { get; set; }

        public DateTime? TimeStarted { get; set; }

        public DateTime? TimeFinished { get; set; }

        public DateTime LastModified { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] LastModifiedTimestamp { get; set; }

        [Key]
        public long JobInternalId { get; set; }

        public DateTime? StatusLastModified { get; set; }

        public DateTime? StatusLastModifiedByAgent { get; set; }

        public byte? ProgressValue { get; set; }

        [StringLength(256)]
        public string ProgressMessage { get; set; }

        public string ProgressData { get; set; }

        public DateTime? ProgressLastModified { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<JobLog> JobLogs { get; set; }

        public virtual JobConfiguration JobConfiguration { get; set; }

        public virtual Task Task { get; set; }
    }
}
