namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EntityTransactionLog")]
    public partial class EntityTransactionLog
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public EntityTransactionLog()
        {
            EntityChangeLogs = new HashSet<EntityChangeLog>();
            RelatedEntityChangeLogs = new HashSet<RelatedEntityChangeLog>();
        }

        public long EntityTransactionLogId { get; set; }

        public Guid? DiscoverySourceId { get; set; }

        [StringLength(255)]
        public string ContextGenerated { get; set; }

        public DateTime LastModified { get; set; }

        public bool? IsCommitted { get; set; }

        public DateTime TimeAdded { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EntityChangeLog> EntityChangeLogs { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RelatedEntityChangeLog> RelatedEntityChangeLogs { get; set; }
    }
}
