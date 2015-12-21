namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Recovery")]
    public partial class Recovery
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Recovery()
        {
            MonitoringJobStatus = new HashSet<MonitoringJobStatu>();
        }

        public Guid RecoveryId { get; set; }

        [Required]
        [StringLength(256)]
        public string RecoveryName { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte RecoveryAccessibility { get; set; }

        public byte RecoveryEnabled { get; set; }

        public Guid RecoveryTarget { get; set; }

        public Guid RecoveryMonitor { get; set; }

        public bool ResetMonitor { get; set; }

        public byte? ExecuteOnState { get; set; }

        public Guid? ExecuteOnDiagnostic { get; set; }

        public bool RecoveryRemotable { get; set; }

        public byte RecoveryCategory { get; set; }

        public int TimeOut { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MonitoringJobStatu> MonitoringJobStatus { get; set; }
    }
}
