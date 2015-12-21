namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Connector")]
    public partial class Connector
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Connector()
        {
            Alerts = new HashSet<Alert>();
        }

        public Guid ConnectorId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public bool IsInitialized { get; set; }

        public DateTime CurrentBookmark { get; set; }

        public bool IsBackwardCompatible { get; set; }

        public DateTime LastModified { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Alert> Alerts { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
