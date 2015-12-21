namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("StateChangeEvent")]
    public partial class StateChangeEvent
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public StateChangeEvent()
        {
            MonitoringJobStatus = new HashSet<MonitoringJobStatu>();
        }

        public Guid StateChangeEventId { get; set; }

        public Guid StateId { get; set; }

        public byte NewHealthState { get; set; }

        public byte OldHealthState { get; set; }

        public string Context { get; set; }

        public DateTime TimeGenerated { get; set; }

        public DateTime TimeAdded { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MonitoringJobStatu> MonitoringJobStatus { get; set; }

        public virtual State State { get; set; }
    }
}
