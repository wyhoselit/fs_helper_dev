namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MonitorType")]
    public partial class MonitorType
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MonitorType()
        {
            Monitors = new HashSet<Monitor>();
            MonitorTypeSchemaReferences = new HashSet<MonitorTypeSchemaReference>();
            MonitorTypeStates = new HashSet<MonitorTypeState>();
            OverrideableParameters = new HashSet<OverrideableParameter>();
        }

        public Guid MonitorTypeId { get; set; }

        public Guid ManagementPackId { get; set; }

        [Required]
        [StringLength(256)]
        public string MNTName { get; set; }

        public byte MNTAccessibility { get; set; }

        public string MNTConfigurationXSD { get; set; }

        public string MNTImplementationXML { get; set; }

        public Guid? MNTRunAs { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Monitor> Monitors { get; set; }

        public virtual SecureReference SecureReference { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MonitorTypeSchemaReference> MonitorTypeSchemaReferences { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MonitorTypeState> MonitorTypeStates { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OverrideableParameter> OverrideableParameters { get; set; }
    }
}
