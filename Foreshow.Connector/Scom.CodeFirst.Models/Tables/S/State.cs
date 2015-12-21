namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("State")]
    public partial class State
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public State()
        {
            StateChangeEvents = new HashSet<StateChangeEvent>();
        }

        public Guid StateId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid MonitorId { get; set; }

        public byte HealthState { get; set; }

        public DateTime LastModified { get; set; }

        public DateTime? LastGreenAlertGenerated { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] DatabaseTimeModified { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }

        public virtual Monitor Monitor { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<StateChangeEvent> StateChangeEvents { get; set; }
    }
}
