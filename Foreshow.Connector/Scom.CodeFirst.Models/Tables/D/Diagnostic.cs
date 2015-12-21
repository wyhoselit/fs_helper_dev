namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Diagnostic")]
    public partial class Diagnostic
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Diagnostic()
        {
            MonitoringJobStatus = new HashSet<MonitoringJobStatu>();
        }

        public Guid DiagnosticId { get; set; }

        [Required]
        [StringLength(256)]
        public string DiagnosticName { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte DiagnosticAccessibility { get; set; }

        public byte DiagnosticEnabled { get; set; }

        public Guid DiagnosticTarget { get; set; }

        public Guid DiagnosticMonitor { get; set; }

        public byte? ExecuteOnState { get; set; }

        public bool DiagnosticRemotable { get; set; }

        public byte DiagnosticCategory { get; set; }

        public int TimeOut { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MonitoringJobStatu> MonitoringJobStatus { get; set; }
    }
}
