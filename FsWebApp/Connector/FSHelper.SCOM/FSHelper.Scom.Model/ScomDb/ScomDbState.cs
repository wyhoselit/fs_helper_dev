namespace FSHelper.Scom.Model
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Diagnostics.CodeAnalysis;

    #endregion

    [Table("State")]
    public class ScomDbState
    {
        [SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ScomDbState()
        {
            //StateChangeEvents = new HashSet<StateChangeEvent>();
        }
        [Key]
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

        //public virtual BaseManagedEntity BaseManagedEntity { get; set; }

        //public virtual Monitor Monitor { get; set; }

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        //public virtual ICollection<StateChangeEvent> StateChangeEvents { get; set; }
    }
}